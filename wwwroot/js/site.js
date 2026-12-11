// Turns every table with the "js-datatable" class into a jQuery DataTable.
// Columns with the "actions-column" class (Edit/Delete buttons) are not sortable or searchable.
$(function () {
    $('table.js-datatable').DataTable({
        columnDefs: [
            { targets: 'actions-column', orderable: false, searchable: false }
        ]
    });
});