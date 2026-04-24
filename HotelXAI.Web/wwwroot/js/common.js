// =====================
// TOASTR
// =====================
window.ShowToastr = (type, message) => {
    if (type === "success") {
        toastr.success(message, "Operation Successful", { timeOut: 10000 });
    }
    else if (type === "error") {
        toastr.error(message, "Operation Failed", { timeOut: 10000 });
    }
};


// =====================
// SWEET ALERT
// =====================
window.ShowSwal = (type, message) => {
    if (type === "success") {
        Swal.fire({
            title: "Success Notification",
            text: message,
            icon: "success"
        });
    }
    else if (type === "error") {
        Swal.fire({
            title: "Error Notification",
            text: message,
            icon: "error"
        });
    }
};


// =====================
// QUILL EDITOR
// =====================

// store multiple editors if needed
window.quillEditors = {};

// initialize editor
window.initializeQuill = (editorId) => {
    const element = document.getElementById(editorId);

    if (!element) return;

    // prevent re-initializing
    if (window.quillEditors[editorId]) return;

    const quill = new Quill(element, {
        theme: "snow",
        placeholder: "Enter room description...",
        modules: {
            toolbar: [
                [{ header: [1, 2, false] }],
                ["bold", "italic", "underline"],
                [{ list: "ordered" }, { list: "bullet" }],
                ["link"],
                ["clean"]
            ]
        }
    });

    window.quillEditors[editorId] = quill;
};


// set content into editor (for edit mode)
window.setQuillContent = (editorId, html) => {
    const quill = window.quillEditors[editorId];
    if (!quill) return;

    quill.root.innerHTML = html || "";
};


// get content from editor (on submit)
window.getQuillContent = (editorId) => {
    const quill = window.quillEditors[editorId];
    if (!quill) return "";

    return quill.root.innerHTML;
};


// =====================
// BOOTSTRAP MODAL
// =====================
window.showModal = (modalId) => {
    const modalElement = document.getElementById(modalId);
    if (modalElement) {
        const modal = new bootstrap.Modal(modalElement, { backdrop: 'static', keyboard: false });
        modal.show();
    }
};

window.hideModal = (modalId) => {
    const modalElement = document.getElementById(modalId);
    if (modalElement) {
        const modal = bootstrap.Modal.getInstance(modalElement);
        if (modal) {
            modal.hide();
        }
    }
};

window.scrollToBottom = (element) => {
    if (element) {
        element.scrollTop = element.scrollHeight;
    }
};