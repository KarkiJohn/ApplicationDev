window.themeManager = {
    toggle: function() {
        const html = document.documentElement;
        const currentTheme = html.getAttribute('data-theme');
        const newTheme = currentTheme === 'dark' ? 'light' : 'dark';
        
        html.setAttribute('data-theme', newTheme);
        localStorage.setItem('theme', newTheme);
        
        return newTheme;
    },
    
    init: function() {
        const savedTheme = localStorage.getItem('theme') || 'light';
        document.documentElement.setAttribute('data-theme', savedTheme);
        return savedTheme;
    },
    
    getTheme: function() {
        return document.documentElement.getAttribute('data-theme') || 'light';
    }
};

// Initialize theme on page load
document.addEventListener('DOMContentLoaded', function() {
    window.themeManager.init();
});