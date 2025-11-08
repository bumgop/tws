(() => {
    function handleStaffClick(e) {
        const clickable = e.target.closest('.staff-card-clickable');
        if (!clickable) return;
        
        const teamCard = e.target.closest('.team-card');
        if (!teamCard || !teamCard.classList.contains('center')) return;
        
        const name = teamCard.dataset.name;
        const role = teamCard.dataset.role;
        const biography = teamCard.dataset.biography;
        const imageUrl = teamCard.querySelector('img')?.src;
        
        if (!biography) return;
        
        e.preventDefault();
        e.stopPropagation();
        openStaffDetailModal(name, role, biography, imageUrl);
    }
    
    function openStaffDetailModal(name, role, biography, imageUrl) {
        const modal = document.createElement('div');
        modal.className = 'modal fade';
        modal.innerHTML = `
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">${name}</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>
                    <div class="modal-body">
                        <div class="row">
                            <div class="col-md-4 text-center">
                                <img src="${imageUrl}" class="img-fluid rounded-circle mb-3" style="width:200px; height:200px; object-fit:cover;" alt="${name}">
                                <p class="text-muted">${role}</p>
                            </div>
                            <div class="col-md-8">
                                <h6 class="mb-3">Biography</h6>
                                <p style="white-space: pre-wrap;">${biography}</p>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                    </div>
                </div>
            </div>
        `;
        
        document.body.appendChild(modal);
        const bsModal = new bootstrap.Modal(modal);
        bsModal.show();
        
        modal.addEventListener('hidden.bs.modal', () => {
            modal.remove();
        });
    }
    
    document.addEventListener('click', handleStaffClick);
})();
