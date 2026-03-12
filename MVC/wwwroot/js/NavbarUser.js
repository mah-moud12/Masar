 (function () {
            const topbar = document.querySelector('.topbar');
            const footer = document.querySelector('.site-footer');

            function updateSpacing() {
                const topH = topbar ? topbar.offsetHeight : 0;
                const footerH = footer ? footer.offsetHeight : 0;

                // set CSS vars for potential use
                document.documentElement.style.setProperty('--masar-topbar-height', topH + 'px');
                document.documentElement.style.setProperty('--masar-footer-height', footerH + 'px');

                // add spacing to main content to avoid overlap
                const main = document.querySelector('main') || document.querySelector('.container');
                if (main) {
                    main.style.paddingTop = (topH + 16) + 'px';
                    main.style.paddingBottom = (footerH + 16) + 'px';
                } else {
                    document.body.style.paddingTop = (topH + 16) + 'px';
                    document.body.style.paddingBottom = (footerH + 16) + 'px';
                }
            }

            // mobile menu toggle
            const toggle = document.getElementById('menuToggle');
            const panel = document.getElementById('mobile-menu');

            function setOpen(open) {
                if (!toggle || !panel) return;
                panel.hidden = !open;
                toggle.setAttribute('aria-expanded', String(open));
                document.documentElement.style.overflow = open ? 'hidden' : '';
            }

            toggle?.addEventListener('click', () => {
                const isOpen = toggle.getAttribute('aria-expanded') === 'true';
                setOpen(!isOpen);
            });

            panel?.addEventListener('click', (e) => {
                if (e.target.tagName === 'A') setOpen(false);
            });

            window.addEventListener('load', updateSpacing);
            window.addEventListener('resize', updateSpacing);
        })();