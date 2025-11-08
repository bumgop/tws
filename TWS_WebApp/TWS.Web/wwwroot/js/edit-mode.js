(() => {
    let editMode = sessionStorage.getItem('editMode') === 'true';

    function toggleEditMode() {
        editMode = !editMode;
        sessionStorage.setItem('editMode', editMode);
        document.querySelectorAll('[data-editable-page]').forEach(el => {
            if (editMode) {
                el.classList.add('editable-active');
                if (!el.querySelector('.edit-icon')) {
                    const icon = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
                    icon.setAttribute('class', 'edit-icon ms-2');
                    icon.setAttribute('width', '16');
                    icon.setAttribute('height', '16');
                    icon.setAttribute('fill', '#0d6efd');
                    icon.setAttribute('viewBox', '0 0 16 16');
                    icon.style.cursor = 'pointer';
                    icon.innerHTML = '<path d="M15.502 1.94a.5.5 0 0 1 0 .706L14.459 3.69l-2-2L13.502.646a.5.5 0 0 1 .707 0l1.293 1.293zm-1.75 2.456-2-2L4.939 9.21a.5.5 0 0 0-.121.196l-.805 2.414a.25.25 0 0 0 .316.316l2.414-.805a.5.5 0 0 0 .196-.12l6.813-6.814z"/><path fill-rule="evenodd" d="M1 13.5A1.5 1.5 0 0 0 2.5 15h11a1.5 1.5 0 0 0 1.5-1.5v-6a.5.5 0 0 0-1 0v6a.5.5 0 0 1-.5.5h-11a.5.5 0 0 1-.5-.5v-11a.5.5 0 0 1 .5-.5H9a.5.5 0 0 0 0-1H2.5A1.5 1.5 0 0 0 1 2.5v11z"/>';
                    icon.onclick = (e) => {
                        e.preventDefault();
                        e.stopPropagation();
                        openEditModal(el);
                    };
                    el.appendChild(icon);
                }
            } else {
                el.classList.remove('editable-active');
                const icon = el.querySelector('.edit-icon');
                if (icon) icon.remove();
            }
        });
        
        const btn = document.getElementById('edit-mode-toggle');
        if (btn) {
            btn.textContent = editMode ? 'Exit Edit Mode' : 'Edit Mode';
            btn.className = editMode ? 'btn btn-danger btn-sm ms-3' : 'btn btn-primary btn-sm ms-3';
            btn.style.cssText = 'position:fixed; top:70px; right:20px; z-index:1050;';
        }
    }

    function openEditModal(element) {
        const page = element.getAttribute('data-editable-page');
        const key = element.getAttribute('data-editable-key');
        const currentContent = element.textContent.replace(/\s*$/, '').trim();
        
        const modal = document.createElement('div');
        modal.className = 'modal fade';
        modal.innerHTML = `
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">Edit Content</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>
                    <div class="modal-body">
                        <p><strong>Page:</strong> ${page}</p>
                        <p><strong>Element:</strong> ${key}</p>
                        <textarea class="form-control" id="edit-content" rows="4">${currentContent}</textarea>
                        <div class="form-text mt-2">
                            <span id="char-count">${currentContent.length}</span> characters
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                        <button type="button" class="btn btn-primary" id="save-content">Save</button>
                    </div>
                </div>
            </div>
        `;
        
        document.body.appendChild(modal);
        const bsModal = new bootstrap.Modal(modal);
        bsModal.show();
        
        const textarea = modal.querySelector('#edit-content');
        const charCount = modal.querySelector('#char-count');
        textarea.addEventListener('input', () => {
            charCount.textContent = textarea.value.length;
        });
        
        modal.querySelector('#save-content').onclick = async () => {
            const newContent = textarea.value;
            const token = document.querySelector('meta[name="x-csrf-token"]')?.getAttribute('content');
            
            try {
                const res = await fetch('/Admin/SiteContent/QuickEdit', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                        'RequestVerificationToken': token
                    },
                    body: JSON.stringify({ page, elementKey: key, newContent })
                });
                
                const data = await res.json();
                if (res.ok && data.success) {
                    if (data.message) {
                        alert(data.message);
                    }
                    if (data.message && data.message.includes('Proposal')) {
                        // Don't update UI for proposals
                        bsModal.hide();
                    } else {
                        // Update UI for direct changes
                        element.childNodes[0].textContent = newContent;
                        bsModal.hide();
                    }
                } else {
                    alert(data.error || 'Failed to save');
                }
            } catch (err) {
                console.error(err);
                alert('Failed to save');
            }
        };
        
        modal.addEventListener('hidden.bs.modal', () => {
            modal.remove();
        });
    }

    function initEditModeButton() {
        const isAdminOrEditor = document.body.getAttribute('data-admin-user') === 'true' || document.body.getAttribute('data-editor-user') === 'true';
        if (!isAdminOrEditor) return;
        
        if (document.getElementById('edit-mode-toggle')) return;
        
        const nav = document.querySelector('.navbar-nav');
        if (nav) {
            const li = document.createElement('li');
            li.className = 'nav-item';
            li.innerHTML = '<button id="edit-mode-toggle" class="btn btn-primary btn-sm ms-3" style="position:fixed; top:70px; right:20px; z-index:1050;">Edit Mode</button>';
            nav.appendChild(li);
            
            document.getElementById('edit-mode-toggle').onclick = toggleEditMode;
            
            if (editMode) {
                setTimeout(() => {
                    toggleEditMode();
                    toggleEditMode();
                }, 100);
            }
        }
    }
    
    document.addEventListener('DOMContentLoaded', initEditModeButton);
    document.addEventListener('contentLoaded', initEditModeButton);
    window.addEventListener('load', initEditModeButton);
})();
