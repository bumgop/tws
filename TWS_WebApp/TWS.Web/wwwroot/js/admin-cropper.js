// admin-cropper.js
(() => {
    let cropper = null;
    let currentFile = null;         // original File (if selected from local)
    let currentImageInput = null;   // reference to the ImageUrl input element
    let cropperModalInstance = null; // Singleton Bootstrap modal instance
    const token = document.querySelector('meta[name="x-csrf-token"]')?.getAttribute('content');

    function initCropModal() {
        const cropperModalEl = document.getElementById('cropperModal');
        if (!cropperModalEl) return;
        // Create the modal instance only once
        if (!cropperModalInstance) {
            cropperModalInstance = new bootstrap.Modal(cropperModalEl);
        }

        const imgEl = document.getElementById('cropperImage');
        const saveBtn = document.getElementById('cropperSaveBtn');

        // Prevent multiple event handlers
        saveBtn.removeEventListener('click', saveBtn._cropperHandler || (() => { }));
        saveBtn._cropperHandler = async function () {
            if (!cropper) return;
            // Get maximum size canvas to constrain final file size (adjust as needed)
            const canvas = cropper.getCroppedCanvas({
                maxWidth: 2000,
                maxHeight: 2000,
                imageSmoothingQuality: 'high'
            });

            if (!canvas) {
                alert('Unable to get cropped result.');
                return;
            }

            // Convert canvas to Blob (webp for smaller size; fallback to jpeg)
            const mime = 'image/webp';
            canvas.toBlob(async (blob) => {
                if (!blob) {
                    alert('Failed to convert crop to file.');
                    return;
                }

                // Upload the blob using the same upload endpoint
                const form = new FormData();
                // Use actual blob type, fallback to jpeg if browser doesn't support webp
                const actualType = blob.type || 'image/jpeg';
                const ext = actualType === 'image/webp' ? 'webp' : 'jpg';
                const fileName = `cropped.${ext}`;
                // Ensure blob has proper content type
                const typedBlob = blob.type ? blob : new Blob([blob], { type: 'image/jpeg' });
                form.append('file', typedBlob, fileName);
                form.append('kind', 'image');
                form.append('__RequestVerificationToken', token);

                try {
                    const res = await fetch('/admin/upload/file', {
                        method: 'POST',
                        body: form,
                        credentials: 'same-origin'
                    });
                    const data = await res.json();
                    if (!res.ok || data.error) {
                        alert(data.error || 'Upload failed');
                        return;
                    }

                    // Set the returned URL into the linked image input and update preview
                    if (currentImageInput) {
                        currentImageInput.value = data.url;
                        currentImageInput.dispatchEvent(new Event('input'));
                    }

                    // Find preview area near the input and update
                    const preview = findPreviewForInput(currentImageInput);
                    if (preview) {
                        preview.innerHTML = `
                            <img src="${data.url}" class="img-fluid rounded" style="max-height:160px;" />
                            <div class="mt-2">
                                <button type="button" class="btn btn-sm btn-outline-secondary recrop-btn">Recrop</button>
                                <button type="button" class="btn btn-sm btn-danger delete-file-btn">Remove</button>
                            </div>
                        `;
                        // Re-attach handlers for the new buttons
                        setTimeout(() => attachCropperHandlers(), 50);
                    }

                    // Close the modal using the singleton instance
                    if (cropperModalInstance) {
                        cropperModalInstance.hide();
                    }
                } catch (err) {
                    console.error(err);
                    alert('Upload failed');
                }
            }, mime, 0.92);
        };
        saveBtn.addEventListener('click', saveBtn._cropperHandler);

        // When the modal is hidden, destroy cropper and revoke object URL if needed
        cropperModalEl.removeEventListener('hidden.bs.modal', cropperModalEl._cropperHiddenHandler || (() => { }));
        cropperModalEl._cropperHiddenHandler = () => {
            if (cropper) {
                cropper.destroy();
                cropper = null;
            }
            if (currentFile && currentFile.previewUrl) {
                URL.revokeObjectURL(currentFile.previewUrl);
                currentFile.previewUrl = null;
            }
        };
        cropperModalEl.addEventListener('hidden.bs.modal', cropperModalEl._cropperHiddenHandler);
    }

    function findPreviewForInput(inputEl) {
        if (!inputEl) return null;
        // preview is the next .preview element in the form block
        const parent = inputEl.closest('.mb-3') || inputEl.closest('.col-md-5') || document;
        if (!parent) return null;
        return parent.querySelector('.image-preview');
    }

    // Attach to all image dropzones / file inputs
    function attachCropperHandlers() {
        document.querySelectorAll('.upload-dropzone[data-kind="image"]').forEach(zone => {
            const fileInput = zone.querySelector('.file-input');
            const browseBtn = zone.querySelector('.btn-browse');

            // locate the text input bound to ImageUrl in the same block
            const parentBlock = zone.closest('.mb-3');
            const imageUrlInput = parentBlock ? parentBlock.querySelector('input[asp-for="ImageUrl"], input[name="ImageUrl"], input[id$="ImageUrl"]') : null;

            // Remove existing event listeners to prevent conflicts with admin-upload.js
            const newBrowseBtn = browseBtn.cloneNode(true);
            browseBtn.parentNode.replaceChild(newBrowseBtn, browseBtn);

            const newFileInput = fileInput.cloneNode(true);
            fileInput.parentNode.replaceChild(newFileInput, fileInput);

            // when browse clicked -> open file picker
            newBrowseBtn.addEventListener('click', (e) => {
                e.preventDefault();
                e.stopPropagation();
                newFileInput.click();
            });

            // when a file is chosen, open cropper modal
            newFileInput.addEventListener('change', (e) => {
                e.preventDefault();
                e.stopPropagation();
                const file = e.target.files?.[0];
                if (!file) return;
                openCropperWithFile(file, imageUrlInput);
            });

            // Override drop handler to prevent admin-upload.js from handling it
            zone.addEventListener('drop', (e) => {
                e.preventDefault();
                e.stopPropagation();
                zone.classList.remove('drag-over');
                const file = e.dataTransfer?.files?.[0];
                if (file && file.type.startsWith('image/')) {
                    openCropperWithFile(file, imageUrlInput);
                }
            }, true); // Use capture to override other handlers

            // Add drag over effects
            zone.addEventListener('dragover', (e) => {
                e.preventDefault();
                zone.classList.add('drag-over');
            });

            zone.addEventListener('dragleave', (e) => {
                zone.classList.remove('drag-over');
            });
        });

        // Handle recrop buttons
        document.querySelectorAll('.recrop-btn').forEach(btn => {
            btn.addEventListener('click', (e) => {
                e.preventDefault();
                const preview = btn.closest('.preview');
                const img = preview?.querySelector('img');
                if (!img || !img.src) return;

                // Find the associated ImageUrl input
                const parentBlock = btn.closest('.mb-3');
                const imageUrlInput = parentBlock?.querySelector('input[asp-for="ImageUrl"], input[name="ImageUrl"], input[id$="ImageUrl"]');

                // Load the current image for recropping
                fetch(img.src)
                    .then(response => response.blob())
                    .then(blob => {
                        const file = new File([blob], 'current-image.jpg', { type: blob.type });
                        openCropperWithFile(file, imageUrlInput);
                    })
                    .catch(err => {
                        console.error('Failed to load image for recropping:', err);
                        alert('Failed to load image for recropping');
                    });
            });
        });

        // Handle delete file buttons
        document.querySelectorAll('.delete-file-btn').forEach(btn => {
            btn.addEventListener('click', (e) => {
                e.preventDefault();
                if (confirm('Are you sure you want to remove this image?')) {
                    const preview = btn.closest('.preview');
                    const parentBlock = btn.closest('.mb-3');
                    const imageUrlInput = parentBlock?.querySelector('input[asp-for="ImageUrl"], input[name="ImageUrl"], input[id$="ImageUrl"]');

                    if (imageUrlInput) {
                        imageUrlInput.value = '';
                        imageUrlInput.dispatchEvent(new Event('input'));
                    }

                    if (preview) {
                        preview.innerHTML = '';
                    }
                }
            });
        });
    }

    function openCropperWithFile(file, imageInput) {
        // Only images
        if (!file.type.startsWith('image/')) {
            alert('Please choose an image file.');
            return;
        }

        // track current input so we set ImageUrl after upload
        currentImageInput = imageInput;

        // prepare object URL and show modal
        const previewUrl = URL.createObjectURL(file);
        currentFile = { file, previewUrl };

        const imgEl = document.getElementById('cropperImage');
        imgEl.src = previewUrl;

        // show modal using the singleton instance
        const modalEl = document.getElementById('cropperModal');
        if (!cropperModalInstance) {
            cropperModalInstance = new bootstrap.Modal(modalEl);
        }
        cropperModalInstance.show();

        // wait for modal to be shown, then init cropper
        modalEl.removeEventListener('shown.bs.modal', modalEl._cropperShownHandler || (() => { }));
        modalEl._cropperShownHandler = function handler() {
            modalEl.removeEventListener('shown.bs.modal', handler);
            if (cropper) {
                cropper.destroy();
                cropper = null;
            }

            cropper = new Cropper(imgEl, {
                aspectRatio: 3 / 2,
                viewMode: 1,
                autoCropArea: 0.8,
                background: false,
                movable: true,
                zoomable: true,
                rotatable: false,
                scalable: true,
                cropBoxMovable: false,
                cropBoxResizable: false,
                dragMode: 'move',
                modal: true,
                guides: true,
                center: true,
                highlight: true,
                responsive: true,
                wheelZoomRatio: 0.1,
                checkOrientation: false,
            });
        };
        modalEl.addEventListener('shown.bs.modal', modalEl._cropperShownHandler);
    }

    // Initialize after DOM ready and after admin-upload.js has run
    document.addEventListener('DOMContentLoaded', () => {
        // Delay initialization to ensure admin-upload.js has attached its handlers first
        setTimeout(() => {
            initCropModal();
            attachCropperHandlers();
        }, 100);
    });

    // Also initialize when new content is loaded dynamically
    document.addEventListener('contentLoaded', () => {
        setTimeout(() => {
            attachCropperHandlers();
        }, 100);
    });

})();