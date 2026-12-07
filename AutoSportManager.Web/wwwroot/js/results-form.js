document.querySelectorAll('[data-testid="result-row"]').forEach(function (row) {
    var status = row.querySelector('.js-status');
    var position = row.querySelector('.js-position');
    var reason = row.querySelector('.js-reason');

    function update() {
        position.disabled = status.value !== 'Finished';
        reason.disabled = status.value !== 'DQ';
        if (position.disabled) position.value = '';
        if (reason.disabled) reason.value = '';
    }

    status.addEventListener('change', update);
    update();
});
