// Show the chosen photo right away (Activities 2 and 4)
var upload = document.querySelector('input[type="file"]');
if (upload) {
    upload.onchange = function () {
        if (upload.files[0]) {
            document.getElementById('imgPhoto').src = URL.createObjectURL(upload.files[0]);
        }
    };
}

// Search the table of users (Activity 1)
var search = document.getElementById('search');
if (search) {
    search.oninput = function () {
        var rows = document.querySelectorAll('#Table1 tr');
        for (var i = 1; i < rows.length; i++) {
            rows[i].hidden = rows[i].textContent.toLowerCase().indexOf(search.value.toLowerCase()) < 0;
        }
    };
}

// Click a food photo to choose it in the dropdown (Activity 5)
var product = document.getElementById('ddlProduct');
if (product) {
    var photos = document.querySelectorAll('.product');
    var mark = function () {
        for (var i = 0; i < photos.length; i++) {
            photos[i].setAttribute('aria-pressed', photos[i].value === product.value);
        }
    };
    for (var i = 0; i < photos.length; i++) {
        photos[i].onclick = function () { product.value = this.value; mark(); };
    }
    product.onchange = mark;
    mark();
}

// Show the name under the photo while typing (Activity 2)
var fullName = document.getElementById('fullName');
if (fullName) {
    var first = document.getElementById('txtFirstName');
    var last = document.getElementById('txtLastName');
    var showName = function () {
        fullName.textContent = (first.value + ' ' + last.value).trim() || 'Your name';
    };
    first.oninput = last.oninput = showName;
    showName();
}
