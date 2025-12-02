// Global function to truncate text in select options
function truncateSelectOptions(selectElement, maxLength) {
    $(selectElement + ' option').each(function () {
        var text = $(this).text();
        var originalText = text;

        if (text.length > maxLength) {
            $(this).text(text.substring(0, maxLength) + '...');

            // Store the original text as data attribute for tooltip
            $(this).attr('title', originalText);
        }
    });
}

// Apply truncation to all select elements
function applyGlobalTruncation(maxLength) {
    $('select').each(function () {
        var selectId = '#' + $(this).attr('id');
        if ($(this).attr('id')) {
            truncateSelectOptions(selectId, maxLength);
        }
    });
}

// Document ready function to apply to all existing dropdowns
$(document).ready(function () {
    // Apply to all select elements when page loads
    applyGlobalTruncation(50);

    // Also apply when any AJAX request completes (for dynamically loaded dropdowns)
    $(document).ajaxComplete(function () {
        setTimeout(function () {
            applyGlobalTruncation(50);
        }, 100);
    });
});