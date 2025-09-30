// Kuaför Sistemi - Customer UI JavaScript

document.addEventListener('DOMContentLoaded', function() {
    // Initialize components
    initBackToTop();
    initNavbarScroll();
    initAnimations();
    initTooltips();
    initSearchFunctionality();
    initCartFunctionality();
});

// Back to Top Button
function initBackToTop() {
    const backToTopBtn = document.getElementById('backToTop');
    
    if (backToTopBtn) {
        window.addEventListener('scroll', function() {
            if (window.pageYOffset > 300) {
                backToTopBtn.classList.add('show');
            } else {
                backToTopBtn.classList.remove('show');
            }
        });
        
        backToTopBtn.addEventListener('click', function() {
            window.scrollTo({
                top: 0,
                behavior: 'smooth'
            });
        });
    }
}

// Navbar Scroll Effect
function initNavbarScroll() {
    const navbar = document.querySelector('.navbar');
    
    if (navbar) {
        window.addEventListener('scroll', function() {
            if (window.pageYOffset > 100) {
                navbar.classList.add('navbar-scrolled');
            } else {
                navbar.classList.remove('navbar-scrolled');
            }
        });
    }
}

// Animations
function initAnimations() {
    // Intersection Observer for fade-in animations
    const observerOptions = {
        threshold: 0.1,
        rootMargin: '0px 0px -50px 0px'
    };
    
    const observer = new IntersectionObserver(function(entries) {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('fade-in-up');
                observer.unobserve(entry.target);
            }
        });
    }, observerOptions);
    
    // Observe elements with animation class
    document.querySelectorAll('.animate-on-scroll').forEach(el => {
        observer.observe(el);
    });
}

// Initialize Tooltips
function initTooltips() {
    const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.map(function(tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });
}

// Search Functionality
function initSearchFunctionality() {
    const searchForm = document.querySelector('form[role="search"]');
    const searchInput = document.querySelector('input[type="search"]');
    
    if (searchForm && searchInput) {
        searchForm.addEventListener('submit', function(e) {
            e.preventDefault();
            const query = searchInput.value.trim();
            
            if (query) {
                performSearch(query);
            }
        });
        
        // Auto-complete functionality
        searchInput.addEventListener('input', function() {
            const query = this.value.trim();
            if (query.length > 2) {
                showSearchSuggestions(query);
            } else {
                hideSearchSuggestions();
            }
        });
    }
}

// Cart Functionality
function initCartFunctionality() {
    // Update cart badge
    updateCartBadge();
    
    // Cart item management
    document.addEventListener('click', function(e) {
        if (e.target.classList.contains('add-to-cart')) {
            e.preventDefault();
            const productId = e.target.dataset.productId;
            addToCart(productId);
        }
        
        if (e.target.classList.contains('remove-from-cart')) {
            e.preventDefault();
            const productId = e.target.dataset.productId;
            removeFromCart(productId);
        }
        
        if (e.target.classList.contains('btn-wishlist')) {
            e.preventDefault();
            const productId = e.target.dataset.productId;
            toggleWishlist(productId, e.target);
        }
    });
}

// Search Functions
function performSearch(query) {
    showLoading();
    
    // Simulate API call
    setTimeout(() => {
        hideLoading();
        window.location.href = `/Ara?q=${encodeURIComponent(query)}`;
    }, 500);
}

function showSearchSuggestions(query) {
    // Create suggestions dropdown
    const suggestions = [
        'Saç kesimi',
        'Saç boyama',
        'Makyaj',
        'Cilt bakımı',
        'Nail art'
    ].filter(item => item.toLowerCase().includes(query.toLowerCase()));
    
    if (suggestions.length > 0) {
        createSuggestionsDropdown(suggestions);
    }
}

function hideSearchSuggestions() {
    const dropdown = document.querySelector('.search-suggestions');
    if (dropdown) {
        dropdown.remove();
    }
}

function createSuggestionsDropdown(suggestions) {
    hideSearchSuggestions(); // Remove existing dropdown
    
    const searchInput = document.querySelector('input[type="search"]');
    const dropdown = document.createElement('div');
    dropdown.className = 'search-suggestions position-absolute bg-white border rounded shadow-lg';
    dropdown.style.cssText = 'top: 100%; left: 0; right: 0; z-index: 1000; max-height: 200px; overflow-y: auto;';
    
    suggestions.forEach(suggestion => {
        const item = document.createElement('div');
        item.className = 'suggestion-item p-2 border-bottom cursor-pointer';
        item.textContent = suggestion;
        item.addEventListener('click', () => {
            searchInput.value = suggestion;
            performSearch(suggestion);
        });
        dropdown.appendChild(item);
    });
    
    searchInput.parentElement.style.position = 'relative';
    searchInput.parentElement.appendChild(dropdown);
}

// Cart Functions
function addToCart(productId) {
    showLoading();
    
    // Simulate API call
    setTimeout(() => {
        hideLoading();
        
        // Update cart count
        const cartBadge = document.querySelector('.navbar-nav .badge');
        if (cartBadge) {
            const currentCount = parseInt(cartBadge.textContent) || 0;
            cartBadge.textContent = currentCount + 1;
        }
        
        showToast('Ürün sepete eklendi!', 'success');
        
        // Store in localStorage
        const cart = JSON.parse(localStorage.getItem('cart') || '[]');
        const existingItem = cart.find(item => item.productId === productId);
        
        if (existingItem) {
            existingItem.quantity += 1;
        } else {
            cart.push({ productId, quantity: 1 });
        }
        
        localStorage.setItem('cart', JSON.stringify(cart));
    }, 500);
}

function removeFromCart(productId) {
    showLoading();
    
    setTimeout(() => {
        hideLoading();
        
        // Update cart count
        const cartBadge = document.querySelector('.navbar-nav .badge');
        if (cartBadge) {
            const currentCount = parseInt(cartBadge.textContent) || 0;
            if (currentCount > 0) {
                cartBadge.textContent = currentCount - 1;
            }
        }
        
        showToast('Ürün sepetten çıkarıldı!', 'info');
        
        // Remove from localStorage
        const cart = JSON.parse(localStorage.getItem('cart') || '[]');
        const updatedCart = cart.filter(item => item.productId !== productId);
        localStorage.setItem('cart', JSON.stringify(updatedCart));
    }, 500);
}

function updateCartBadge() {
    const cart = JSON.parse(localStorage.getItem('cart') || '[]');
    const totalItems = cart.reduce((sum, item) => sum + item.quantity, 0);
    
    const cartBadge = document.querySelector('.navbar-nav .badge');
    if (cartBadge) {
        cartBadge.textContent = totalItems;
        
        if (totalItems === 0) {
            cartBadge.style.display = 'none';
        } else {
            cartBadge.style.display = 'inline-block';
        }
    }
}

// Wishlist Functions
function toggleWishlist(productId, button) {
    const isInWishlist = button.classList.contains('active');
    
    if (isInWishlist) {
        removeFromWishlist(productId, button);
    } else {
        addToWishlist(productId, button);
    }
}

function addToWishlist(productId, button) {
    showLoading();
    
    setTimeout(() => {
        hideLoading();
        button.classList.add('active');
        button.innerHTML = '<i class="fas fa-heart"></i>';
        showToast('Ürün favorilere eklendi!', 'success');
        
        // Store in localStorage
        const wishlist = JSON.parse(localStorage.getItem('wishlist') || '[]');
        if (!wishlist.includes(productId)) {
            wishlist.push(productId);
            localStorage.setItem('wishlist', JSON.stringify(wishlist));
        }
    }, 300);
}

function removeFromWishlist(productId, button) {
    showLoading();
    
    setTimeout(() => {
        hideLoading();
        button.classList.remove('active');
        button.innerHTML = '<i class="far fa-heart"></i>';
        showToast('Ürün favorilerden çıkarıldı!', 'info');
        
        // Remove from localStorage
        const wishlist = JSON.parse(localStorage.getItem('wishlist') || '[]');
        const updatedWishlist = wishlist.filter(id => id !== productId);
        localStorage.setItem('wishlist', JSON.stringify(updatedWishlist));
    }, 300);
}

// Appointment Functions
function bookAppointment(businessId, serviceId) {
    if (!isLoggedIn()) {
        showLoginModal();
        return;
    }
    
    window.location.href = `/Randevu/Al?business=${businessId}&service=${serviceId}`;
}

function cancelAppointment(appointmentId) {
    if (confirm('Randevunuzu iptal etmek istediğinizden emin misiniz?')) {
        showLoading();
        
        // Simulate API call
        setTimeout(() => {
            hideLoading();
            showToast('Randevu başarıyla iptal edildi!', 'success');
            
            // Refresh the page or update the UI
            location.reload();
        }, 1000);
    }
}

// Utility Functions
function showLoading() {
    const loader = document.createElement('div');
    loader.id = 'globalLoader';
    loader.className = 'position-fixed top-0 start-0 w-100 h-100 d-flex align-items-center justify-content-center';
    loader.style.cssText = 'background: rgba(255,255,255,0.8); z-index: 9999;';
    loader.innerHTML = '<div class="loading-spinner"></div>';
    
    document.body.appendChild(loader);
}

function hideLoading() {
    const loader = document.getElementById('globalLoader');
    if (loader) {
        loader.remove();
    }
}

function showToast(message, type = 'info') {
    const toast = document.createElement('div');
    toast.className = `alert alert-${type} alert-dismissible fade show position-fixed`;
    toast.style.cssText = 'top: 20px; right: 20px; z-index: 9999; min-width: 300px; max-width: 400px;';
    toast.innerHTML = `
        ${message}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;
    
    document.body.appendChild(toast);
    
    // Auto remove after 5 seconds
    setTimeout(() => {
        if (toast.parentNode) {
            toast.remove();
        }
    }, 5000);
}

function showLoginModal() {
    // Create and show login modal
    const modal = document.createElement('div');
    modal.className = 'modal fade';
    modal.innerHTML = `
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Giriş Yapın</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <p>Bu işlemi gerçekleştirmek için giriş yapmanız gerekiyor.</p>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">İptal</button>
                    <a href="/Giris" class="btn btn-primary">Giriş Yap</a>
                </div>
            </div>
        </div>
    `;
    
    document.body.appendChild(modal);
    const bootstrapModal = new bootstrap.Modal(modal);
    bootstrapModal.show();
    
    // Remove modal from DOM when hidden
    modal.addEventListener('hidden.bs.modal', () => {
        modal.remove();
    });
}

function isLoggedIn() {
    // Check if user is logged in (implement based on your auth system)
    return localStorage.getItem('userToken') !== null;
}

function formatPrice(price) {
    return new Intl.NumberFormat('tr-TR', {
        style: 'currency',
        currency: 'TRY'
    }).format(price);
}

function formatDate(date) {
    return new Intl.DateTimeFormat('tr-TR', {
        year: 'numeric',
        month: 'long',
        day: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
    }).format(new Date(date));
}

// Rating Functions
function renderStars(rating, maxRating = 5) {
    let stars = '';
    const fullStars = Math.floor(rating);
    const hasHalfStar = rating % 1 !== 0;
    
    for (let i = 0; i < fullStars; i++) {
        stars += '<i class="fas fa-star text-warning"></i>';
    }
    
    if (hasHalfStar) {
        stars += '<i class="fas fa-star-half-alt text-warning"></i>';
    }
    
    const emptyStars = maxRating - Math.ceil(rating);
    for (let i = 0; i < emptyStars; i++) {
        stars += '<i class="far fa-star text-warning"></i>';
    }
    
    return stars;
}

// Image Lazy Loading
function initLazyLoading() {
    const images = document.querySelectorAll('img[data-src]');
    
    const imageObserver = new IntersectionObserver((entries, observer) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                const img = entry.target;
                img.src = img.dataset.src;
                img.classList.remove('lazy');
                observer.unobserve(img);
            }
        });
    });
    
    images.forEach(img => imageObserver.observe(img));
}

// Initialize lazy loading when DOM is ready
document.addEventListener('DOMContentLoaded', initLazyLoading);

// Smooth scrolling for anchor links
document.querySelectorAll('a[href^="#"]').forEach(anchor => {
    anchor.addEventListener('click', function(e) {
        e.preventDefault();
        const target = document.querySelector(this.getAttribute('href'));
        if (target) {
            target.scrollIntoView({
                behavior: 'smooth',
                block: 'start'
            });
        }
    });
});

// Form validation helpers
function validateEmail(email) {
    const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return re.test(email);
}

function validatePhone(phone) {
    const re = /^[\+]?[0-9\s\-\(\)]{10,}$/;
    return re.test(phone);
}

// Export functions for global use
window.KuaforSistemi = {
    showToast,
    showLoading,
    hideLoading,
    addToCart,
    removeFromCart,
    toggleWishlist,
    bookAppointment,
    cancelAppointment,
    formatPrice,
    formatDate,
    renderStars,
    validateEmail,
    validatePhone
};
