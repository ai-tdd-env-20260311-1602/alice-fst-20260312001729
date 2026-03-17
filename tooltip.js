document.addEventListener('DOMContentLoaded', function() {
    const submitBtn = document.getElementById('submitBtn');
    const tooltip = document.getElementById('submitTooltip');

    if (!submitBtn || !tooltip) {
        console.error('Submit button or tooltip element not found');
        return;
    }

    // Show tooltip on hover
    submitBtn.addEventListener('mouseenter', function() {
        tooltip.classList.add('visible');
        tooltip.setAttribute('aria-hidden', 'false');
    });

    // Hide tooltip on mouse leave
    submitBtn.addEventListener('mouseleave', function() {
        tooltip.classList.remove('visible');
        tooltip.setAttribute('aria-hidden', 'true');
    });

    // Show tooltip on focus
    submitBtn.addEventListener('focus', function() {
        tooltip.classList.add('visible');
        tooltip.setAttribute('aria-hidden', 'false');
    });

    // Hide tooltip on blur
    submitBtn.addEventListener('blur', function() {
        tooltip.classList.remove('visible');
        tooltip.setAttribute('aria-hidden', 'true');
    });

    // Handle form submission
    const form = document.getElementById('mainForm');
    if (form) {
        form.addEventListener('submit', function(e) {
            e.preventDefault();
            console.log('Form submitted');
        });
    }
});
