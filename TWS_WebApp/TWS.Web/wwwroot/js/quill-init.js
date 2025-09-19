document.addEventListener("DOMContentLoaded", function () {
    var container = document.querySelector("#editor-container");
    if (!container) {
        return;
    }

    console.log("Quill init script running...");

    // Initialize Quill
    var quill = new Quill("#editor-container", {
        theme: "snow",
        placeholder: "Write your story here...",
        modules: {
            toolbar: [
                ["bold", "italic", "underline"],
                [{ list: "ordered" }, { list: "bullet" }],
                ["link", "blockquote"],
                ["clean"]
            ]
        }
    });

    var hiddenInput = document.querySelector('input[name="FullText"]');
    if (!hiddenInput) {
        console.error("No hidden FullText input found.");
        return;
    }

    if (hiddenInput.value) {
        quill.root.innerHTML = hiddenInput.value;
    }

    var form = hiddenInput.closest("form");
    form.addEventListener("submit", function () {
        hiddenInput.value = quill.root.innerHTML;
    });
});