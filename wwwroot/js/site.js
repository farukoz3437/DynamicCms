// Sidebar toggle
function toggleSidebar() {
    document.getElementById('sidebar').classList.toggle('open');
}

// Close sidebar on outside click (mobile)
document.addEventListener('click', function(e) {
    var sidebar = document.getElementById('sidebar');
    if (sidebar && sidebar.classList.contains('open') && !sidebar.contains(e.target) && !e.target.closest('.topbar-toggle')) {
        sidebar.classList.remove('open');
    }
});

// Nav group toggle
document.querySelectorAll('.nav-group > .nav-item').forEach(function(item) {
    item.addEventListener('click', function(e) {
        e.preventDefault();
        this.parentElement.classList.toggle('open');
    });
});

// Active nav item highlight
(function() {
    var path = window.location.pathname;
    document.querySelectorAll('.sidebar-nav .nav-item').forEach(function(item) {
        var href = item.getAttribute('href');
        if (href && href !== '#' && path.startsWith(href)) {
            item.classList.add('active');
            var parent = item.closest('.nav-group');
            if (parent) parent.classList.add('open');
        }
    });
})();

// Auto-dismiss alerts after 5 seconds
document.querySelectorAll('.alert').forEach(function(alert) {
    setTimeout(function() {
        alert.style.opacity = '0';
        alert.style.transform = 'translateY(-10px)';
        setTimeout(function() { alert.remove(); }, 300);
    }, 5000);
});
