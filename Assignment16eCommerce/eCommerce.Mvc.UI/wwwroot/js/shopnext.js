document.addEventListener('DOMContentLoaded', () => {
      // 1. BNPL Calculator Logic
      const rangeInput = document.getElementById('bnpl-range-input');
      const valDisplay = document.getElementById('slider-val-display');
      const installmentNodes = document.querySelectorAll('.installment-val');
      const cardInterestNode = document.getElementById('card-interest-display');

      function updateBNPL(val) {
        const total = parseFloat(val);
        valDisplay.textContent = `$${total.toLocaleString()}`;
        const installment = (total / 4).toFixed(2);
        installmentNodes.forEach(node => {
          node.textContent = `$${installment}`;
        });
        // Estimated credit card interest ~13.7% over equivalent term
        const estimatedInterest = (total * 0.137).toFixed(2);
        if (cardInterestNode) {
          cardInterestNode.textContent = `+$${estimatedInterest}`;
        }
      }

      if (rangeInput) {
        rangeInput.addEventListener('input', (e) => updateBNPL(e.target.value));
        updateBNPL(rangeInput.value);
      }

      // 2. Filter Tabs
      const tabs = document.querySelectorAll('.filter-tab');
      const productItems = document.querySelectorAll('.product-item');

      tabs.forEach(tab => {
        tab.addEventListener('click', () => {
          tabs.forEach(t => {
            t.classList.remove('bg-primary', 'text-on-primary', 'font-bold');
            t.classList.add('bg-surface-container-lowest', 'text-on-surface-variant', 'font-semibold');
          });
          tab.classList.add('bg-primary', 'text-on-primary', 'font-bold');
          tab.classList.remove('bg-surface-container-lowest', 'text-on-surface-variant', 'font-semibold');

          const filter = tab.getAttribute('data-filter');
          productItems.forEach(item => {
            if (filter === 'all') {
              item.style.display = 'flex';
            } else {
              const itemCats = item.getAttribute('data-category') || '';
              if (itemCats.includes(filter)) {
                item.style.display = 'flex';
              } else {
                item.style.display = 'none';
              }
            }
          });
        });
      });

      // 3. Wishlist Toggle
      const wishlistButtons = document.querySelectorAll('.wishlist-btn');
      wishlistButtons.forEach(btn => {
        btn.addEventListener('click', (e) => {
          e.stopPropagation();
          const icon = btn.querySelector('.material-symbols-outlined');
          const isFavorited = icon.style.fontVariationSettings.includes("'FILL' 1");
          if (isFavorited) {
            icon.style.fontVariationSettings = "'FILL' 0";
            btn.classList.remove('text-tertiary');
            btn.classList.add('text-outline');
            showToast('Wishlist Updated', 'Product removed from your saved list.');
          } else {
            icon.style.fontVariationSettings = "'FILL' 1";
            btn.classList.add('text-tertiary');
            btn.classList.remove('text-outline');
            showToast('Saved to Wishlist', 'Product added to your saved list.');
          }
        });
      });

      // 4. Cart Flyout Open & Close
      const cartBackdrop = document.getElementById('cart-drawer-backdrop');
      const cartPanel = document.getElementById('cart-drawer-panel');
      const closeCartBtn = document.getElementById('close-cart-btn');
      const shellCartTrigger = document.querySelector('[data-cart-trigger]');

      function openCart() {
        if (!cartBackdrop || !cartPanel) return;
        cartBackdrop.classList.remove('opacity-0', 'pointer-events-none');
        cartBackdrop.classList.add('opacity-100');
        cartPanel.classList.remove('translate-x-full');
      }

      function closeCart() {
        if (!cartBackdrop || !cartPanel) return;
        cartBackdrop.classList.add('opacity-0', 'pointer-events-none');
        cartBackdrop.classList.remove('opacity-100');
        cartPanel.classList.add('translate-x-full');
      }

      if (shellCartTrigger) {
        shellCartTrigger.addEventListener('click', openCart);
      }
      if (closeCartBtn) {
        closeCartBtn.addEventListener('click', closeCart);
      }
      if (cartBackdrop) {
        cartBackdrop.addEventListener('click', (e) => {
          if (e.target === cartBackdrop) closeCart();
        });
      }

      // 5. Quick Add to Bag Trigger
      const quickAddBtns = document.querySelectorAll('.quick-add-btn');
      let bagCount = 2;
      const countEl = document.getElementById('cart-items-count');

      quickAddBtns.forEach(btn => {
        btn.addEventListener('click', () => {
          const title = btn.getAttribute('data-title') || 'Product';
          const price = btn.getAttribute('data-price') || '199.00';
          bagCount++;
          if (countEl) countEl.textContent = bagCount;

          showToast('Added to Cart', `${title} ($${price}) added.`);
          openCart();
        });
      });

      // 6. Toast Notification Helper
      const toast = document.getElementById('shopnext-toast');
      const toastTitle = document.getElementById('toast-title');
      const toastDesc = document.getElementById('toast-desc');
      let toastTimer;

      function showToast(title, desc) {
        if (!toast) return;
        clearTimeout(toastTimer);
        toastTitle.textContent = title;
        toastDesc.textContent = desc;
        toast.classList.remove('translate-y-24', 'opacity-0', 'pointer-events-none');
        toast.classList.add('translate-y-0', 'opacity-100');

        toastTimer = setTimeout(() => {
          toast.classList.add('translate-y-24', 'opacity-0', 'pointer-events-none');
          toast.classList.remove('translate-y-0', 'opacity-100');
        }, 3200);
      }

      // 7. Live Countdown Ticker
      const timerNode = document.getElementById('hero-timer');
      let remainingSec = 3 * 3600 + 47 * 60 + 19;
      setInterval(() => {
        if (remainingSec > 0) remainingSec--;
        const h = String(Math.floor(remainingSec / 3600)).padStart(2, '0');
        const m = String(Math.floor((remainingSec % 3600) / 60)).padStart(2, '0');
        const s = String(remainingSec % 60).padStart(2, '0');
        if (timerNode) timerNode.textContent = `${h}:${m}:${s}`;
      }, 1000);
    });