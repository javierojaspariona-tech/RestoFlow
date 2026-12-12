// Login / Registro: ojito de contraseña y filtros de escritura
(function () {
    // ---- Ojito: mostrar / ocultar contraseña ----
    document.querySelectorAll('.pass-toggle').forEach(function (btn) {
        btn.addEventListener('click', function () {
            var input = btn.parentElement.querySelector('input');
            var mostrar = input.type === 'password';
            input.type = mostrar ? 'text' : 'password';
            btn.setAttribute('aria-label', mostrar ? 'Ocultar contraseña' : 'Mostrar contraseña');
            btn.querySelector('i').className = mostrar ? 'bi bi-eye-slash' : 'bi bi-eye';
            input.focus();
        });
    });

    // ---- Nombres y apellidos: solo letras, espacios, apostrofe y guion ----
    var noLetra = /[^A-Za-z\u00C1\u00C9\u00CD\u00D3\u00DA\u00DC\u00D1\u00E1\u00E9\u00ED\u00F3\u00FA\u00FC\u00F1 '\-]/g;
    document.querySelectorAll('[data-solo-letras]').forEach(function (el) {
        el.addEventListener('input', function () {
            el.value = el.value.replace(noLetra, '').replace(/^\s+/, '').replace(/\s{2,}/g, ' ');
        });
        el.addEventListener('blur', function () { el.value = el.value.trim(); });
    });

    // ---- Telefono: solo digitos, maximo 9 (acepta pegar "987 654 321") ----
    document.querySelectorAll('[data-solo-telefono]').forEach(function (el) {
        el.addEventListener('input', function () {
            el.value = el.value.replace(/\D/g, '').slice(0, 9);
        });
    });
})();
