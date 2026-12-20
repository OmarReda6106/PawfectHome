// Pawfect Home JavaScript features.
// 1) Live search/filter without refreshing the page.
// 2) Show/hide password buttons.
// 3) Image URL preview and description character counter in admin forms.
// 4) AJAX availability toggle in the admin animal table.

document.addEventListener("DOMContentLoaded", () => {
    setupLiveAnimalFilter();
    setupPasswordToggles();
    setupImagePreview();
    setupCharacterCounters();
    setupAvailabilityToggles();
    setupConfirmationForms();
});

function setupLiveAnimalFilter() {
    const searchInput = document.querySelector("[data-live-search]");
    const typeSelect = document.querySelector("[data-live-type]");
    const genderSelect = document.querySelector("[data-live-gender]");
    const cards = Array.from(document.querySelectorAll("[data-animal-card]"));
    const rows = Array.from(document.querySelectorAll("[data-animal-row]"));
    const resultCount = document.querySelector("[data-result-count]");
    const emptyState = document.querySelector("[data-empty-state]");

    if ((!searchInput && !typeSelect && !genderSelect) || (cards.length === 0 && rows.length === 0)) {
        return;
    }

    const applyFilter = () => {
        const term = (searchInput?.value || "").trim().toLowerCase();
        const type = typeSelect?.value || "";
        const gender = genderSelect?.value || "";
        let visible = 0;

        const filterItem = (element) => {
            const matchesSearch = !term || (element.dataset.search || "").includes(term);
            const matchesType = !type || element.dataset.type === type;
            const matchesGender = !gender || element.dataset.gender === gender;
            const show = matchesSearch && matchesType && matchesGender;
            element.classList.toggle("d-none", !show);
            if (show) visible++;
        };

        cards.forEach((card) => {
            const column = card.closest("[data-animal-column]") || card;
            const before = visible;
            filterItem(card);
            column.classList.toggle("d-none", card.classList.contains("d-none"));
            if (card.classList.contains("d-none") && visible > before) visible--;
        });

        rows.forEach(filterItem);

        if (resultCount) {
            resultCount.textContent = `${visible} ${visible === 1 ? "pet" : "pets"} found`;
        }

        if (emptyState) {
            emptyState.classList.toggle("d-none", visible !== 0);
        }
    };

    searchInput?.addEventListener("input", applyFilter);
    typeSelect?.addEventListener("change", applyFilter);
    genderSelect?.addEventListener("change", applyFilter);
    applyFilter();
}

function setupPasswordToggles() {
    document.querySelectorAll("[data-password-toggle]").forEach((button) => {
        button.addEventListener("click", () => {
            const input = document.getElementById(button.dataset.passwordToggle);
            if (!input) return;

            const showing = input.type === "text";
            input.type = showing ? "password" : "text";
            button.textContent = showing ? "Show" : "Hide";
            button.setAttribute("aria-label", showing ? "Show password" : "Hide password");
            input.focus();
        });
    });
}

function setupImagePreview() {
    const input = document.querySelector("[data-image-url-input]");
    const preview = document.querySelector("[data-image-preview]");
    if (!input || !preview) return;

    const updatePreview = () => {
        preview.src = input.value.trim() || "/images/pets/default-pet.svg";
    };

    input.addEventListener("input", updatePreview);
    preview.addEventListener("error", () => {
        if (!preview.src.endsWith("/images/pets/default-pet.svg")) {
            preview.src = "/images/pets/default-pet.svg";
        }
    });
    updatePreview();
}

function setupCharacterCounters() {
    document.querySelectorAll("[data-character-counter]").forEach((field) => {
        const counter = document.getElementById(field.dataset.characterCounter);
        if (!counter) return;

        const update = () => {
            counter.textContent = `${field.value.length} / ${field.maxLength} characters`;
        };

        field.addEventListener("input", update);
        update();
    });
}

function setupAvailabilityToggles() {
    document.querySelectorAll("[data-toggle-availability]").forEach((button) => {
        button.addEventListener("click", async () => {
            const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
            const originalText = button.textContent;
            button.disabled = true;
            button.textContent = "Updating...";

            try {
                const response = await fetch(button.dataset.toggleAvailability, {
                    method: "POST",
                    headers: {
                        "RequestVerificationToken": token || "",
                        "X-Requested-With": "XMLHttpRequest"
                    }
                });

                if (!response.ok) {
                    throw new Error("The update could not be completed.");
                }

                const data = await response.json();
                button.textContent = data.label;
                button.className = data.isAvailable
                    ? "btn btn-sm btn-success rounded-pill"
                    : "btn btn-sm btn-secondary rounded-pill";
                button.title = data.message;
            } catch (error) {
                button.textContent = originalText;
                window.alert(error.message || "Something went wrong. Please try again.");
            } finally {
                button.disabled = false;
            }
        });
    });
}

function setupConfirmationForms() {
    document.querySelectorAll("form[data-confirm-message]").forEach((form) => {
        form.addEventListener("submit", (event) => {
            if (!window.confirm(form.dataset.confirmMessage)) {
                event.preventDefault();
            }
        });
    });
}
