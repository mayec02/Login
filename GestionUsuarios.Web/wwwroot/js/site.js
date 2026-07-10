/**
 * Gestión de Usuarios — CEPLAN
 * Interacciones del lado del cliente
 *
 * Módulos:
 *   1. Toggle de contraseña (mostrar / ocultar)
 *   2. Toggle de tipo de documento (DNI / CE)
 *   3. Botón "Ingresar" (se habilita solo cuando ambos campos tienen contenido)
 *   4. Validación del formulario de login
 *   5. Gestión de sesión con aviso de expiración por inactividad
 *   6. Cierre de toasts (automático a los 6s con barra de progreso, o manual)
 *   7. Edición inline en el perfil (foco al hacer clic en el lápiz)
 */
(function () {
    'use strict';

    const $ = (id) => document.getElementById(id);

    // 1. TOGGLE DE CONTRASEÑA ----------------------------------------
    const togglePasswordBtn = $('togglePassword');
    const passwordInput = $('inputContrasena');

    if (togglePasswordBtn && passwordInput) {
        togglePasswordBtn.addEventListener('click', function () {
            const isPassword = passwordInput.getAttribute('type') === 'password';
            passwordInput.setAttribute('type', isPassword ? 'text' : 'password');
            const icon = this.querySelector('i');
            icon.classList.toggle('bi-eye');
            icon.classList.toggle('bi-eye-slash');
        });
    }

    // 2. TOGGLE DNI / CE ---------------------------------------------
    const docButtons = document.querySelectorAll('.doc-toggle-btn');
    const tipoDocumentoInput = $('tipoDocumento');

    docButtons.forEach(function (btn) {
        btn.addEventListener('click', function () {
            docButtons.forEach((b) => b.classList.remove('active'));
            this.classList.add('active');
            if (tipoDocumentoInput) {
                tipoDocumentoInput.value = this.getAttribute('data-doc');
            }
        });
    });

    // 3. BOTÓN "INGRESAR" ---------------------------------------------
    const usuarioInput = $('inputUsuario');
    const btnIngresar = $('btnIngresar');

    function refreshLoginButton() {
        if (!btnIngresar || !usuarioInput || !passwordInput) return;
        const completo = usuarioInput.value.trim() !== '' && passwordInput.value.trim() !== '';
        btnIngresar.disabled = !completo;
    }

    if (usuarioInput && passwordInput && btnIngresar) {
        usuarioInput.addEventListener('input', refreshLoginButton);
        passwordInput.addEventListener('input', refreshLoginButton);
        refreshLoginButton();
    }

    // 4. VALIDACIÓN DEL FORMULARIO DE LOGIN --------------------------
    const loginForm = $('loginForm');
    const loginSpinner = $('loginSpinner');
    const btnText = document.querySelector('.btn-text');

    if (loginForm) {
        loginForm.addEventListener('submit', function (e) {
            let valido = true;
            clearFieldError(usuarioInput);
            clearFieldError(passwordInput);

            if (!usuarioInput.value.trim()) { showFieldError(usuarioInput, 'El usuario es obligatorio.'); valido = false; }
            if (!passwordInput.value.trim()) { showFieldError(passwordInput, 'La contraseña es obligatoria.'); valido = false; }

            if (!valido) {
                e.preventDefault();
                return;
            }

            // Indicador de carga
            if (loginSpinner && btnText) {
                btnText.textContent = 'Ingresando...';
                loginSpinner.classList.remove('d-none');
            }
        });
    }

    function showFieldError(field, message) {
        if (!field) return;
        field.classList.add('is-invalid');
        const group = field.closest('.field-group');
        if (!group) return;
        let error = group.querySelector('.field-error');
        if (!error) {
            error = document.createElement('span');
            error.className = 'field-error';
            group.appendChild(error);
        }
        error.textContent = message;
    }

    function clearFieldError(field) {
        if (!field) return;
        field.classList.remove('is-invalid');
        const group = field.closest('.field-group');
        const error = group && group.querySelector('.field-error');
        if (error) error.textContent = '';
    }

    // 5. GESTIÓN DE SESIÓN (aviso de expiración) ---------------------
    const sessionModal = $('sessionModal');

    if (sessionModal && window.bootstrap) {
        // El tiempo de inactividad se define una sola vez en el servidor (SessionSettings.cs)
        // y llega hasta aquí a través del atributo data-timeout-minutes del modal.
        const timeoutMinutes = parseInt(sessionModal.dataset.timeoutMinutes, 10) || 20;
        const SESSION_TIMEOUT = timeoutMinutes * 60 * 1000;
        const WARNING_BEFORE = 60 * 1000;  // avisar 60 s antes
        const HEARTBEAT_INTERVAL = 60 * 1000; // como máximo, un ping real al servidor por minuto
        let sessionTimer = null;
        let countdownTimer = null;
        let lastHeartbeat = 0;

        const modal = new bootstrap.Modal(sessionModal);
        const countdownEl = $('sessionCountdown');
        const btnExtend = $('btnExtendSession');

        function resetSessionTimer() {
            clearTimeout(sessionTimer);
            clearInterval(countdownTimer);
            sessionTimer = setTimeout(showSessionWarning, SESSION_TIMEOUT - WARNING_BEFORE);
        }

        function showSessionWarning() {
            let restante = 60;
            if (countdownEl) countdownEl.textContent = restante;
            modal.show();
            countdownTimer = setInterval(function () {
                restante--;
                if (countdownEl) countdownEl.textContent = restante;
                if (restante <= 0) {
                    clearInterval(countdownTimer);
                    closeSession();
                }
            }, 1000);
        }

        // Le avisa al servidor que hubo actividad real: esto es lo que de verdad
        // renueva la cookie de sesión (SlidingExpiration), no solo el contador visual.
        function pingServer() {
            fetch('/Profile/ExtendSession', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': getAntiForgeryToken()
                }
            }).catch(function () { /* si falla, el propio expiro del token lo resolverá */ });
        }

        function extendSession() {
            pingServer();
            modal.hide();
            clearInterval(countdownTimer);
            resetSessionTimer();
        }

        function closeSession() {
            window.location.href = '/Account/Login?expired=true';
        }

        function getAntiForgeryToken() {
            const input = document.querySelector('input[name="__RequestVerificationToken"]');
            return input ? input.value : '';
        }

        if (btnExtend) btnExtend.addEventListener('click', extendSession);

        ['mousemove', 'keypress', 'click', 'scroll', 'touchstart'].forEach(function (evt) {
            document.addEventListener(evt, function () {
                if (sessionModal.classList.contains('show')) return;

                resetSessionTimer();

                const now = Date.now();
                if (now - lastHeartbeat > HEARTBEAT_INTERVAL) {
                    lastHeartbeat = now;
                    pingServer();
                }
            }, { passive: true });
        });

        resetSessionTimer();
    }

    // 6. CIERRE DE TOASTS (automático con barra de progreso + manual) --
    const TOAST_AUTO_DISMISS = 6000; // 6 segundos

    document.querySelectorAll('.toast-container').forEach(function (container) {
        const progress = container.querySelector('.toast-progress');
        if (progress) {
            progress.style.animationDuration = TOAST_AUTO_DISMISS + 'ms';
        }
        setTimeout(function () { container.remove(); }, TOAST_AUTO_DISMISS);
    });

    document.querySelectorAll('.toast-close').forEach(function (btn) {
        btn.addEventListener('click', function () {
            const toast = this.closest('.toast-container');
            if (toast) toast.remove();
        });
    });

    // 7. EDICIÓN INLINE EN PERFIL (foco al pulsar el lápiz) ----------
    document.querySelectorAll('.edit-icon').forEach(function (icon) {
        icon.addEventListener('click', function () {
            const input = this.closest('.input-with-icon')?.querySelector('input');
            if (input) { input.removeAttribute('readonly'); input.focus(); }
        });
    });
})();
