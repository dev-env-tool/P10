window.submitFormById = (id) => {
    const form = document.getElementById(id);

    if (form instanceof HTMLFormElement) {
        form.requestSubmit();
    }
};