document.addEventListener("DOMContentLoaded", () => {
    const token = document.querySelector('meta[name="x-csrf-token"]')?.getAttribute('content');

    function attachDropzone(dropzone) {
        const kind = dropzone.dataset.kind || 'image';
        const fileInput = dropzone.querySelector('.file-input');
        const browseButton = dropzone.querySelector('.btn-browse');

        const parent = dropzone.closest('.mb-3');
        const urlInput = parent.querySelector('input[asp-for="ImageUrl"], input[name="ImageUrl"], input[id$="ImageUrl"]') ||
            parent.querySelector('input[asp-for="AudioUrl"], input[name="AudioUrl"], input[id$="AudioUrl"]');
        const preview = parent.querySelector('.preview');

        const upload = async (file) => {
            const form = new FormData();
            form.append('file', file);
            form.append('kind', kind);

            try {
                const response = await fetch('/admin/upload/file', {
                    method: 'POST',
                    headers: {
                        'RequestVerificationToken': token
                    },
                    body: form,
                    credentials: 'same-origin'
                });

                const data = await response.json();
                if (!response.ok || data.error) {
                    alert(data.error || 'Upload failed');
                    return;
                }

                if (urlInput) {
                    urlInput.value = data.url;
                    urlInput.dispatchEvent(new Event('input'));
                }

                if (preview) {
                    if (kind === 'image') {
                        preview.innerHTML = `<img src="${data.url}" class="img-fluid rounded" style="max-height: 160px;" />`;
                    } else {
                        preview.innerHTML = `<audio controls src="${data.url}"></audio>`;
                    }
                }
            }
            catch (err) {
                console.error(err);
                alert('Upload failed');
            }
        };

        dropzone.addEventListener('dragover', (e) => {
            e.preventDefault();
            dropzone.classList.add('drag-over');
        });
        dropzone.addEventListener('dragLeave', (e) => {
            dropzone.classList.remove('drag-over');
        });
        dropzone.addEventListener('drop', (e) => {
            e.preventDefault();
            dropzone.classList.remove('drag-over');
            const file = e.dataTransfer.files?.[0];
            if (file) {
                upload(file);
            }
        });

        browseButton?.addEventListener('click', (e) => {
            fileInput.click();
        });

        fileInput?.addEventListener('change', (e) => {
            const file = fileInput.files?.[0];
            if (file) {
                upload(file);
            }
        });
    }
    document.querySelectorAll('.upload-dropzone').forEach(attachDropzone);
});