function validateForm() {
    var content = document.getElementById("phone").value;
    console.log(content);
    if (content != "") {
        console.log("Good phone number!");
        return true;
    } else {
        alert( "Please Type your number.");
        return false;
    }
}

function openForm() {
    document.getElementById("myForm").style.display = "block";
}

function threatClosed(){
document.getElementById("myForm").style.display = "none";
    console.log("Security threat detected and avoided.")
}