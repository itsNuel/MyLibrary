// Turns every table with the "js-datatable" class into a jQuery DataTable.
// Columns with the "actions-column" class (Edit/Delete buttons) are not sortable or searchable.
$(function () {
    $('table.js-datatable').DataTable({
        columnDefs: [
            { targets: 'actions-column', orderable: false, searchable: false }
        ]
    });
});

// Shows a BootBox confirmation dialog before submitting any form with a "data-confirm" attribute.
// Optional attributes: data-confirm-title, data-confirm-button, data-confirm-class.
$(document).on('submit', 'form[data-confirm]', function (event) {
    event.preventDefault();

    var form = this;
    var $form = $(form);

    bootbox.confirm({
        title: $form.data('confirm-title') || 'Please confirm',
        message: $('<p class="mb-0"></p>').text($form.data('confirm')),
        buttons: {
            cancel: { label: 'Cancel', className: 'btn-secondary' },
            confirm: {
                label: $form.data('confirm-button') || 'Yes',
                className: $form.data('confirm-class') || 'btn-primary'
            }
        },
        callback: function (confirmed) {
            if (confirmed) {
                form.submit();
            }
        }
    });
});