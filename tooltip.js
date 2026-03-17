document.addEventListener('DOMContentLoaded', function() {
    const submitBtn = document.getElementById('submitBtn');
    const tooltip = document.getElementById('submitTooltip');

    if (submitBtn && tooltip) {
        submitBtn.addEventListener('mouseenter', function() {
            tooltip.classList.add('visible');
        });

        submitBtn.addEventListener('mouseleave', function() {
            tooltip.classList.remove('visible');
        });

        submitBtn.addEventListener('focus', function() {
            tooltip.classList.add('visible');
        });

        submitBtn.addEventListener('blur', function() {
            tooltip.classList.remove('visible');
        });
    }
});
