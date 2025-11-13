$(document).ready(function () {
    $("#itemForm").submit(function (e) {
        e.preventDefault();

        var token = $('input[name="__RequestVerificationToken"]').val();
        var name = $("#itemName").val().trim();
        var description = $("#itemDescription").val().trim();
        var category = $("#itemCategory").val().trim();
        var amount = parseFloat($("#itemAmount").val());

        if (!name || !description || !category || isNaN(amount) || amount <= 0) {
            $("#errorMsg").text("All fields are required and amount must be > 0.");
            return;
        }

        $.ajax({
            url: '/Item/Add',
            type: 'POST',
            data: {
                __RequestVerificationToken: token,
                Name: name,
                Description: description,
                Category: category,
                Amount : amount
            },
            success: function (result) {
                if (result.error) {
                    alert(result.error);
                } else {
                    $('#itemListContainer').load('/Item/ItemListPartial');
                    $("#itemName").val('');
                    $("#itemDescription").val('');
                    $("#itemCategory").val('');
                    $("#itemAmount").val('');
                }
            },
            error: function () {
                alert("Error adding item.");
            }
        });
    });
});
