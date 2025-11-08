(() => {
    let editMode = false;

    function initCarouselEdit() {
        const isAdminOrEditor = document.body.getAttribute('data-admin-user') === 'true' || document.body.getAttribute('data-editor-user') === 'true';
        if (!isAdminOrEditor) return;

        setupCarouselHandlers();
        
        setInterval(() => {
            const btn = document.getElementById('edit-mode-toggle');
            const newEditMode = btn && btn.textContent.includes('Exit');
            if (newEditMode !== editMode) {
                editMode = newEditMode;
                toggleCarouselControls();
            }
        }, 100);
    }

    function toggleCarouselControls() {
        document.querySelectorAll('.delete-card-btn, .edit-card-btn, #add-staff-btn, #add-testimonial-btn').forEach(el => {
            el.style.display = editMode ? 'block' : 'none';
        });
    }

    function setupCarouselHandlers() {
        // Add staff - use event delegation
        document.addEventListener('click', (e) => {
            if (e.target.id === 'add-staff-btn') {
                e.preventDefault();
                e.stopPropagation();
                openAddStaffModal();
            }
        });

        // Add testimonial
        const addTestimonialBtn = document.getElementById('add-testimonial-btn');
        if (addTestimonialBtn && !addTestimonialBtn._handlerAttached) {
            addTestimonialBtn._handlerAttached = true;
            addTestimonialBtn.addEventListener('click', () => {
                const quote = prompt('Testimonial quote:');
                if (!quote) return;
                const author = prompt('Author:');
                if (!author) return;
                addTestimonial(quote, author);
            });
        }

        // Staff edit
        document.addEventListener('click', (e) => {
            if (e.target.classList.contains('edit-card-btn') && e.target.closest('.team-carousel-container')) {
                e.preventDefault();
                e.stopPropagation();
                const card = e.target.closest('.team-card');
                openEditStaffModal(card);
            }
        });

        // Staff delete
        document.addEventListener('click', async (e) => {
            if (e.target.classList.contains('delete-card-btn') && e.target.closest('.team-carousel-container')) {
                if (!confirm('Delete this staff member?')) return;
                const card = e.target.closest('.team-card');
                const id = card.dataset.id;
                const token = document.querySelector('meta[name="x-csrf-token"]')?.getAttribute('content');

                try {
                    const res = await fetch('/Admin/Carousel/DeleteStaff', {
                        method: 'POST',
                        headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token },
                        body: JSON.stringify(id)
                    });
                    if (res.ok) {
                        card.remove();
                        window.initTeamCarousel?.();
                    } else {
                        alert('Failed to delete');
                    }
                } catch (err) {
                    console.error(err);
                    alert('Error deleting');
                }
            }

            // Testimonial delete
            if (e.target.classList.contains('delete-card-btn') && e.target.closest('.testimonial-carousel-container')) {
                if (!confirm('Delete this testimonial?')) return;
                const card = e.target.closest('.testimonial-card');
                const id = card.dataset.id;
                const token = document.querySelector('meta[name="x-csrf-token"]')?.getAttribute('content');

                try {
                    const res = await fetch('/Admin/Carousel/DeleteTestimonial', {
                        method: 'POST',
                        headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token },
                        body: JSON.stringify(id)
                    });
                    if (res.ok) {
                        card.remove();
                        window.initTestimonialCarousel?.();
                    } else {
                        alert('Failed to delete');
                    }
                } catch (err) {
                    console.error(err);
                    alert('Error deleting');
                }
            }
        });
    }

    function openAddStaffModal() {
        const modal = document.createElement('div');
        modal.className = 'modal fade';
        modal.innerHTML = `
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">Add Staff Member</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>
                    <div class="modal-body">
                        <div class="mb-3">
                            <label class="form-label">Name</label>
                            <input type="text" class="form-control" id="staff-name" required>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Role(s)</label>
                            <input type="text" class="form-control" id="staff-role" placeholder="e.g., Producer, Writer" required>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Biography</label>
                            <textarea class="form-control" id="staff-bio" rows="4"></textarea>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Profile Image (300x300)</label>
                            <input type="file" class="form-control" id="staff-image" accept="image/*">
                            <div id="crop-container" class="mt-3" style="display:none;">
                                <img id="crop-image" style="max-width:100%;">
                            </div>
                            <input type="hidden" id="staff-image-url">
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                        <button type="button" class="btn btn-primary" id="save-staff-btn">Save</button>
                    </div>
                </div>
            </div>
        `;
        
        document.body.appendChild(modal);
        const bsModal = new bootstrap.Modal(modal);
        bsModal.show();
        
        let cropper = null;
        const fileInput = modal.querySelector('#staff-image');
        const cropContainer = modal.querySelector('#crop-container');
        const cropImage = modal.querySelector('#crop-image');
        
        fileInput.addEventListener('change', (e) => {
            const file = e.target.files[0];
            if (!file) return;
            
            const reader = new FileReader();
            reader.onload = (ev) => {
                cropImage.src = ev.target.result;
                cropContainer.style.display = 'block';
                
                if (cropper) cropper.destroy();
                cropper = new Cropper(cropImage, {
                    aspectRatio: 1,
                    viewMode: 2,
                    minCropBoxWidth: 300,
                    minCropBoxHeight: 300,
                    movable: true,
                    cropBoxMovable: true,
                    cropBoxResizable: false,
                    dragMode: 'move'
                });
            };
            reader.readAsDataURL(file);
        });
        
        modal.querySelector('#save-staff-btn').addEventListener('click', async () => {
            const name = modal.querySelector('#staff-name').value.trim();
            const role = modal.querySelector('#staff-role').value.trim();
            const biography = modal.querySelector('#staff-bio').value.trim();
            
            if (!name || !role) {
                alert('Name and role are required');
                return;
            }
            
            let imageUrl = 'https://placehold.co/300x300';
            
            if (cropper) {
                const canvas = cropper.getCroppedCanvas({ width: 300, height: 300 });
                const blob = await new Promise(resolve => canvas.toBlob(resolve, 'image/jpeg', 0.9));
                
                const formData = new FormData();
                formData.append('file', blob, 'staff.jpg');
                formData.append('category', 'staff');
                const token = document.querySelector('meta[name="x-csrf-token"]')?.getAttribute('content');
                formData.append('__RequestVerificationToken', token);
                
                try {
                    const uploadRes = await fetch('/admin/upload/file', {
                        method: 'POST',
                        body: formData
                    });
                    const uploadData = await uploadRes.json();
                    if (uploadRes.ok && uploadData.url) {
                        imageUrl = uploadData.url;
                    } else {
                        alert('Image upload failed');
                        return;
                    }
                } catch (err) {
                    console.error(err);
                    alert('Image upload error');
                    return;
                }
            }
            
            await addStaff(name, role, biography, imageUrl);
            bsModal.hide();
        });
        
        modal.addEventListener('hidden.bs.modal', () => {
            if (cropper) cropper.destroy();
            modal.remove();
        });
    }
    
    function openEditStaffModal(card) {
        const id = card.dataset.id;
        const name = card.dataset.name;
        const role = card.dataset.role;
        const biography = card.dataset.biography;
        const imageUrl = card.dataset.imageUrl;

        const modal = document.createElement('div');
        modal.className = 'modal fade';
        modal.innerHTML = `
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">Edit Staff Member</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>
                    <div class="modal-body">
                        <div class="mb-3">
                            <label class="form-label">Name</label>
                            <input type="text" class="form-control" id="staff-name" value="${name}" required>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Role(s)</label>
                            <input type="text" class="form-control" id="staff-role" value="${role}" placeholder="e.g., Producer, Writer" required>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Biography</label>
                            <textarea class="form-control" id="staff-bio" rows="4">${biography}</textarea>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Profile Image (300x300)</label>
                            <div class="mb-2">
                                <img src="${imageUrl}" class="img-thumbnail" style="width:150px; height:150px; object-fit:cover;" alt="Current image">
                            </div>
                            <input type="file" class="form-control" id="staff-image" accept="image/*">
                            <small class="text-muted">Leave empty to keep current image</small>
                            <div id="crop-container" class="mt-3" style="display:none;">
                                <img id="crop-image" style="max-width:100%;">
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                        <button type="button" class="btn btn-primary" id="save-staff-btn">Save Changes</button>
                    </div>
                </div>
            </div>
        `;
        
        document.body.appendChild(modal);
        const bsModal = new bootstrap.Modal(modal);
        bsModal.show();
        
        let cropper = null;
        const fileInput = modal.querySelector('#staff-image');
        const cropContainer = modal.querySelector('#crop-container');
        const cropImage = modal.querySelector('#crop-image');
        
        fileInput.addEventListener('change', (e) => {
            const file = e.target.files[0];
            if (!file) return;
            
            const reader = new FileReader();
            reader.onload = (ev) => {
                cropImage.src = ev.target.result;
                cropContainer.style.display = 'block';
                
                if (cropper) cropper.destroy();
                cropper = new Cropper(cropImage, {
                    aspectRatio: 1,
                    viewMode: 2,
                    minCropBoxWidth: 300,
                    minCropBoxHeight: 300,
                    movable: true,
                    cropBoxMovable: true,
                    cropBoxResizable: false,
                    dragMode: 'move'
                });
            };
            reader.readAsDataURL(file);
        });
        
        modal.querySelector('#save-staff-btn').addEventListener('click', async () => {
            const newName = modal.querySelector('#staff-name').value.trim();
            const newRole = modal.querySelector('#staff-role').value.trim();
            const newBiography = modal.querySelector('#staff-bio').value.trim();
            
            if (!newName || !newRole) {
                alert('Name and role are required');
                return;
            }
            
            let newImageUrl = imageUrl;
            
            if (cropper) {
                const canvas = cropper.getCroppedCanvas({ width: 300, height: 300 });
                const blob = await new Promise(resolve => canvas.toBlob(resolve, 'image/jpeg', 0.9));
                
                const formData = new FormData();
                formData.append('file', blob, 'staff.jpg');
                formData.append('category', 'staff');
                const token = document.querySelector('meta[name="x-csrf-token"]')?.getAttribute('content');
                formData.append('__RequestVerificationToken', token);
                
                try {
                    const uploadRes = await fetch('/admin/upload/file', {
                        method: 'POST',
                        body: formData
                    });
                    const uploadData = await uploadRes.json();
                    if (uploadRes.ok && uploadData.url) {
                        newImageUrl = uploadData.url;
                    } else {
                        alert('Image upload failed');
                        return;
                    }
                } catch (err) {
                    console.error(err);
                    alert('Image upload error');
                    return;
                }
            }
            
            await updateStaff(id, newName, newRole, newBiography, newImageUrl);
            bsModal.hide();
        });
        
        modal.addEventListener('hidden.bs.modal', () => {
            if (cropper) cropper.destroy();
            modal.remove();
        });
    }

    async function addStaff(name, role, biography, imageUrl) {
        const token = document.querySelector('meta[name="x-csrf-token"]')?.getAttribute('content');
        try {
            const res = await fetch('/Admin/Carousel/AddStaff', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token },
                body: JSON.stringify({ name, role, biography, imageUrl })
            });
            if (res.ok) {
                sessionStorage.setItem('editMode', 'true');
                location.reload();
            } else {
                alert('Failed to add staff');
            }
        } catch (err) {
            console.error(err);
            alert('Error adding staff');
        }
    }

    async function updateStaff(id, name, role, biography, imageUrl) {
        const token = document.querySelector('meta[name="x-csrf-token"]')?.getAttribute('content');
        try {
            const res = await fetch('/Admin/Carousel/UpdateStaff', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token },
                body: JSON.stringify({ id, name, role, biography, imageUrl })
            });
            if (res.ok) {
                sessionStorage.setItem('editMode', 'true');
                location.reload();
            } else {
                alert('Failed to update staff');
            }
        } catch (err) {
            console.error(err);
            alert('Error updating staff');
        }
    }

    async function addTestimonial(quote, author) {
        const token = document.querySelector('meta[name="x-csrf-token"]')?.getAttribute('content');
        try {
            const res = await fetch('/Admin/Carousel/AddTestimonial', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token },
                body: JSON.stringify({ quote, author })
            });
            if (res.ok) {
                sessionStorage.setItem('editMode', 'true');
                location.reload();
            } else {
                alert('Failed to add testimonial');
            }
        } catch (err) {
            console.error(err);
            alert('Error adding testimonial');
        }
    }

    document.addEventListener('DOMContentLoaded', initCarouselEdit);
})();
