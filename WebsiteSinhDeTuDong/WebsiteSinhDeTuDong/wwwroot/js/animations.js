/**
 * QUIZPRO ACADEMY — animations.js  (v3 — WOW EDITION)
 * Click burst · Fireworks · 3D tilt
 * Magnetic buttons · Ripple · Toast · Confetti · Scroll reveal · Count-up
 */

(function () {
    'use strict';

    /* ══════════════════════════════════════════════
       1. CLICK BURST (starburst on click)
    ══════════════════════════════════════════════ */
    function initClickBurst() {
        // Tắt hoàn toàn trên trang phòng thi
        if (document.getElementById('mainForm')) return;
        // Không bắn burst ở bất kỳ đâu khác - đã bỏ theo yêu cầu
    }

    function spawnBurst(x, y, color) {
        var wrap = document.createElement('div');
        wrap.className = 'click-burst';
        wrap.style.left = x + 'px';
        wrap.style.top = y + 'px';
        document.body.appendChild(wrap);

        var RAYS = 8;
        for (var i = 0; i < RAYS; i++) {
            var ray = document.createElement('div');
            ray.className = 'burst-ray';
            var angle = (360 / RAYS) * i;
            ray.style.cssText = [
                '--angle:' + angle + 'deg;',
                'left:-1.5px;top:' + (-16) + 'px;',
                'background:' + color + ';',
                'animation-delay:' + (i * 0.02) + 's;',
            ].join('');
            wrap.appendChild(ray);
        }

        setTimeout(function () { if (wrap.parentNode) wrap.remove(); }, 600);
    }

    /* ══════════════════════════════════════════════
       4. BUTTON RIPPLE
    ══════════════════════════════════════════════ */
    function initRipple() {
        // Ripple CHỈ cho button ngoài phòng thi và không phải option-btn
        var examPage = !!document.getElementById('mainForm');
        if (examPage) return; // Trang phòng thi: tắt hoàn toàn ripple

        document.querySelectorAll('button, .ripple-host').forEach(function (el) {
            if (el.classList.contains('option-btn')) return;
            addRipple(el);
        });

        new MutationObserver(function (mutations) {
            mutations.forEach(function (m) {
                m.addedNodes.forEach(function (node) {
                    if (node.nodeType !== 1) return;
                    if (node.matches && node.matches('button') && !node.classList.contains('option-btn')) {
                        addRipple(node);
                    }
                    node.querySelectorAll && node.querySelectorAll('button:not(.option-btn)').forEach(addRipple);
                });
            });
        }).observe(document.body, { childList: true, subtree: true });
    }

    function addRipple(el) {
        if (el._rippleAdded) return;
        el._rippleAdded = true;
        el.classList.add('ripple-host');
        el.addEventListener('click', function (e) {
            var rect = el.getBoundingClientRect();
            var size = Math.max(rect.width, rect.height) * 1.8;
            var x = e.clientX - rect.left - size / 2;
            var y = e.clientY - rect.top - size / 2;
            var span = document.createElement('span');
            span.className = 'ripple-circle';
            span.style.cssText = 'width:' + size + 'px;height:' + size + 'px;left:' + x + 'px;top:' + y + 'px;';
            el.appendChild(span);
            span.addEventListener('animationend', function () { span.remove(); });
        });
    }

    /* ══════════════════════════════════════════════
       5. MAGNETIC BUTTONS
    ══════════════════════════════════════════════ */
    function initMagneticButtons() {
        document.querySelectorAll('.btn-magnetic, button.btn-primary, a.btn-primary').forEach(function (btn) {
            btn.addEventListener('mousemove', function (e) {
                var rect = btn.getBoundingClientRect();
                var dx = e.clientX - (rect.left + rect.width / 2);
                var dy = e.clientY - (rect.top + rect.height / 2);
                btn.style.transform = 'translate(' + dx * 0.22 + 'px,' + dy * 0.22 + 'px)';
            });
            btn.addEventListener('mouseleave', function () {
                btn.style.transform = '';
                btn.style.transition = 'transform 0.5s cubic-bezier(0.34,1.56,0.64,1)';
                setTimeout(function () { btn.style.transition = ''; }, 500);
            });
        });
    }

    /* ══════════════════════════════════════════════
       6. 3D TILT CARDS
    ══════════════════════════════════════════════ */
    function initTiltCards() {
        document.querySelectorAll('.hover-lift, .feature-card, .dash-card').forEach(function (card) {
            card.classList.add('tilt-card');
            card.addEventListener('mousemove', function (e) {
                var rect = card.getBoundingClientRect();
                var cx = rect.left + rect.width / 2;
                var cy = rect.top + rect.height / 2;
                var dx = (e.clientX - cx) / (rect.width / 2);
                var dy = (e.clientY - cy) / (rect.height / 2);
                card.style.transform = [
                    'perspective(600px)',
                    'rotateY(' + (dx * 8) + 'deg)',
                    'rotateX(' + (-dy * 6) + 'deg)',
                    'translateY(-6px)',
                    'scale(1.02)',
                ].join(' ');
            });
            card.addEventListener('mouseleave', function () {
                card.style.transform = '';
                card.style.transition = 'transform 0.5s cubic-bezier(0.34,1.56,0.64,1)';
                setTimeout(function () { card.style.transition = ''; }, 500);
            });
        });
    }

    /* ══════════════════════════════════════════════
       7. SCROLL REVEAL
    ══════════════════════════════════════════════ */
    function initScrollReveal() {
        var els = document.querySelectorAll('.reveal');
        if (!els.length) return;
        var observer = new IntersectionObserver(function (entries) {
            entries.forEach(function (e) {
                if (e.isIntersecting) {
                    e.target.classList.add('visible');
                    observer.unobserve(e.target);
                }
            });
        }, { threshold: 0.1 });
        els.forEach(function (el) { observer.observe(el); });
    }

    /* ══════════════════════════════════════════════
       8. NAVBAR SCROLL SHADOW
    ══════════════════════════════════════════════ */
    function initNavbarScroll() {
        var header = document.querySelector('header');
        if (!header) return;
        window.addEventListener('scroll', function () {
            header.classList.toggle('scrolled', window.scrollY > 10);
        }, { passive: true });
    }

    /* ══════════════════════════════════════════════
       9. PAGE TRANSITION
    ══════════════════════════════════════════════ */
    function initPageTransition() {
        if (document.getElementById('mainForm')) return;
        var loader = document.createElement('div');
        loader.id = 'page-loader';
        loader.style.cssText = [
            'position:fixed;inset:0;z-index:99999;',
            'background:rgba(251,248,255,0.94);',
            'backdrop-filter:blur(6px);',
            'display:flex;align-items:center;justify-content:center;',
            'opacity:0;pointer-events:none;',
            'transition:opacity 0.2s ease;',
        ].join('');

        var wrap = document.createElement('div');
        wrap.style.cssText = 'display:flex;flex-direction:column;align-items:center;gap:16px;';
        wrap.innerHTML = [
            '<svg width="48" height="48" viewBox="0 0 48 48" style="animation:spin 0.8s linear infinite;display:block;">',
            '  <circle cx="24" cy="24" r="20" fill="none" stroke="#e8e7f1" stroke-width="4"/>',
            '  <circle cx="24" cy="24" r="20" fill="none" stroke="#00288e" stroke-width="4"',
            '    stroke-dasharray="30 96" stroke-linecap="round" transform="rotate(-90 24 24)"/>',
            '</svg>',
            '<span style="font-family:\'Plus Jakarta Sans\',sans-serif;font-size:13px;font-weight:600;color:#444653;">Đang tải...</span>',
        ].join('');
        loader.appendChild(wrap);
        document.body.appendChild(loader);

        function showLoader() {
            loader.style.opacity = '1';
            loader.style.pointerEvents = 'all';
        }

        document.querySelectorAll('a[href]').forEach(function (a) {
            var href = a.getAttribute('href') || '';
            if (!href || href.startsWith('#') || href.startsWith('javascript') ||
                a.getAttribute('target') === '_blank' || a.hasAttribute('download')) return;
            a.addEventListener('click', function () {
                try {
                    var url = new URL(href, location.href);
                    if (url.origin !== location.origin) return;
                } catch (_) { return; }
                // Không preventDefault - để trình duyệt navigate bình thường
                // Chỉ hiện loader nhanh, không delay
                showLoader();
            });
        });

        document.querySelectorAll('form').forEach(function (form) {
            // Không hiện loader cho form phòng thi (sẽ tự xử lý)
            if (form.id === 'mainForm') return;
            form.addEventListener('submit', function () { showLoader(); });
        });

        window.addEventListener('pageshow', function () {
            loader.style.opacity = '0';
            loader.style.pointerEvents = 'none';
        });
    }

    /* ══════════════════════════════════════════════
       10. TOAST
    ══════════════════════════════════════════════ */
    function initToast() {
        var container = document.getElementById('toast-container');
        if (!container) {
            container = document.createElement('div');
            container.id = 'toast-container';
            document.body.appendChild(container);
        }
        window._toastContainer = container;
    }

    window.showToast = function (message, type, duration) {
        type = type || 'info';
        duration = duration || 3500;
        var container = window._toastContainer || document.getElementById('toast-container');
        if (!container) {
            container = document.createElement('div');
            container.id = 'toast-container';
            document.body.appendChild(container);
            window._toastContainer = container;
        }
        var icons = { success: 'check_circle', error: 'error', info: 'info', warning: 'warning' };
        var toast = document.createElement('div');
        toast.className = 'toast toast-' + type;
        toast.innerHTML =
            '<span class="material-symbols-outlined" style="font-size:18px;font-variation-settings:\'FILL\' 1;">' +
            (icons[type] || 'info') + '</span><span>' + message + '</span>';
        container.appendChild(toast);
        setTimeout(function () {
            toast.classList.add('hide');
            toast.addEventListener('animationend', function () { toast.remove(); });
        }, duration);
    };
    /* ══════════════════════════════════════════════
      10b. CONFIRM MODAL
   ══════════════════════════════════════════════ */
    window.showConfirm = function (message, onConfirm, onCancel) {
        var overlay = document.createElement('div');
        overlay.style.cssText = 'position:fixed;inset:0;background:rgba(0,0,0,0.45);z-index:9998;display:flex;align-items:center;justify-content:center;animation:fadeIn 0.15s ease;';

        overlay.innerHTML = [
            '<div style="background:#fff;border-radius:20px;padding:28px 28px 24px;max-width:400px;width:90%;',
            'box-shadow:0 20px 60px rgba(0,0,0,0.2);border:1px solid #e2e8f0;',
            'animation:slideUp 0.2s cubic-bezier(0.34,1.56,0.64,1);">',
            '<div style="display:flex;align-items:flex-start;gap:14px;margin-bottom:20px;">',
            '<div style="width:40px;height:40px;border-radius:12px;background:#fffbeb;border:1.5px solid #fcd34d;',
            'display:flex;align-items:center;justify-content:center;flex-shrink:0;">',
            '<span class="material-symbols-outlined" style="color:#d97706;font-size:22px;font-variation-settings:\'FILL\' 1;">help</span>',
            '</div>',
            '<div>',
            '<p style="font-size:15px;font-weight:700;color:#1a1b22;margin:0 0 6px;font-family:\'Plus Jakarta Sans\',sans-serif;">Xác nhận</p>',
            '<p style="font-size:14px;color:#444653;margin:0;line-height:1.6;font-family:\'Plus Jakarta Sans\',sans-serif;">' + message + '</p>',
            '</div></div>',
            '<div style="display:flex;gap:10px;justify-content:flex-end;">',
            '<button id="_confirmCancel" style="padding:9px 22px;border-radius:10px;border:1.5px solid #c4c5d5;background:#fff;',
            'font-size:13px;font-weight:600;cursor:pointer;color:#444653;font-family:\'Plus Jakarta Sans\',sans-serif;',
            'transition:background 0.15s;">Hủy</button>',
            '<button id="_confirmOk" style="padding:9px 22px;border-radius:10px;border:none;background:#00288e;color:#fff;',
            'font-size:13px;font-weight:600;cursor:pointer;font-family:\'Plus Jakarta Sans\',sans-serif;',
            'transition:background 0.15s;">Xác nhận</button>',
            '</div></div>',
        ].join('');

        document.body.appendChild(overlay);

        function close() { overlay.style.opacity = '0'; setTimeout(function () { if (overlay.parentNode) overlay.remove(); }, 150); }

        overlay.querySelector('#_confirmOk').onclick = function () { close(); if (onConfirm) onConfirm(); };
        overlay.querySelector('#_confirmCancel').onclick = function () { close(); if (onCancel) onCancel(); };
        overlay.onclick = function (e) { if (e.target === overlay) { close(); if (onCancel) onCancel(); } };
    };
    /* ══════════════════════════════════════════════
       11. MODAL ANIMATE
    ══════════════════════════════════════════════ */
    function initModalAnimate() {
        new MutationObserver(function (mutations) {
            mutations.forEach(function (m) {
                if (m.type !== 'attributes' || m.attributeName !== 'class') return;
                var node = m.target;
                if (!node.classList.contains('modal-overlay')) return;
                if (node.classList.contains('is-open')) {
                    var panel = node.querySelector('[class*="rounded"][class*="shadow"]') ||
                        node.querySelector('[class*="bg-white"]');
                    if (panel) {
                        panel.classList.remove('modal-animate');
                        void panel.offsetWidth;
                        panel.classList.add('modal-animate');
                    }
                }
            });
        }).observe(document.body, { subtree: true, attributes: true, attributeFilter: ['class'] });
    }

    /* ══════════════════════════════════════════════
       12. FIREWORKS (khi nộp bài / xem kết quả tốt)
    ══════════════════════════════════════════════ */
    window.launchFireworks = function (duration) {
        duration = duration || 4000;

        var canvas = document.getElementById('fireworks-canvas');
        if (!canvas) {
            canvas = document.createElement('canvas');
            canvas.id = 'fireworks-canvas';
            document.body.appendChild(canvas);
        }
        canvas.width = window.innerWidth;
        canvas.height = window.innerHeight;
        var ctx = canvas.getContext('2d');

        var particles = [];
        var rockets = [];
        var endTime = Date.now() + duration;

        function Rocket() {
            this.x = 80 + Math.random() * (canvas.width - 160);
            this.y = canvas.height;
            this.vy = -(12 + Math.random() * 6);
            this.vx = (Math.random() - 0.5) * 2;
            this.targetY = 80 + Math.random() * (canvas.height * 0.45);
            this.color = ['#00288e', '#7c3aed', '#059669', '#d97706', '#dc2626', '#0891b2', '#ec4899'][
                Math.floor(Math.random() * 7)
            ];
            this.alive = true;
        }

        function explode(x, y, color) {
            var COUNT = 80 + Math.floor(Math.random() * 60);
            for (var i = 0; i < COUNT; i++) {
                var angle = (Math.PI * 2 / COUNT) * i;
                var speed = 1.5 + Math.random() * 5;
                particles.push({
                    x: x, y: y,
                    vx: Math.cos(angle) * speed,
                    vy: Math.sin(angle) * speed,
                    color: color,
                    alpha: 1,
                    size: 1.5 + Math.random() * 3,
                    gravity: 0.12,
                });
            }
        }

        var frame;
        var lastRocket = 0;

        function draw() {
            ctx.fillStyle = 'rgba(0,0,0,0.15)';
            ctx.fillRect(0, 0, canvas.width, canvas.height);

            var now = Date.now();

            /* Launch rockets */
            if (now < endTime && now - lastRocket > 350 + Math.random() * 300) {
                rockets.push(new Rocket());
                lastRocket = now;
            }

            /* Update rockets */
            rockets = rockets.filter(function (r) {
                r.x += r.vx;
                r.y += r.vy;
                /* Trail */
                ctx.beginPath();
                ctx.arc(r.x, r.y, 2, 0, Math.PI * 2);
                ctx.fillStyle = r.color;
                ctx.globalAlpha = 0.9;
                ctx.fill();
                ctx.globalAlpha = 1;

                if (r.y <= r.targetY) {
                    explode(r.x, r.y, r.color);
                    return false;
                }
                return true;
            });

            /* Update particles */
            particles = particles.filter(function (p) {
                p.vx *= 0.97;
                p.vy *= 0.97;
                p.vy += p.gravity;
                p.x += p.vx;
                p.y += p.vy;
                p.alpha -= 0.017;
                if (p.alpha <= 0) return false;

                ctx.beginPath();
                ctx.arc(p.x, p.y, p.size, 0, Math.PI * 2);
                ctx.fillStyle = p.color;
                ctx.globalAlpha = Math.max(0, p.alpha);
                ctx.fill();
                ctx.globalAlpha = 1;
                return true;
            });

            if (now < endTime || particles.length > 0 || rockets.length > 0) {
                frame = requestAnimationFrame(draw);
            } else {
                ctx.clearRect(0, 0, canvas.width, canvas.height);
                if (canvas.parentNode) canvas.remove();
            }
        }

        draw();

        setTimeout(function () {
            cancelAnimationFrame(frame);
            if (canvas.parentNode) canvas.remove();
        }, duration + 3000);
    };

    /* ══════════════════════════════════════════════
       13. CONFETTI (kết quả nhẹ hơn)
    ══════════════════════════════════════════════ */
    window.fireConfetti = function (count) {
        count = count || 120;
        var canvas = document.getElementById('confetti-canvas');
        if (!canvas) {
            canvas = document.createElement('canvas');
            canvas.id = 'confetti-canvas';
            document.body.appendChild(canvas);
        }
        canvas.width = window.innerWidth;
        canvas.height = window.innerHeight;
        var ctx = canvas.getContext('2d');

        var colors = ['#00288e', '#7c3aed', '#059669', '#d97706', '#dc2626', '#0891b2', '#f59e0b'];
        var particles = [];

        for (var i = 0; i < count; i++) {
            particles.push({
                x: Math.random() * canvas.width,
                y: -10 - Math.random() * 200,
                w: 6 + Math.random() * 8,
                h: 3 + Math.random() * 4,
                color: colors[Math.floor(Math.random() * colors.length)],
                rot: Math.random() * Math.PI * 2,
                vx: (Math.random() - 0.5) * 3.5,
                vy: 2 + Math.random() * 4,
                vr: (Math.random() - 0.5) * 0.22,
                opacity: 1,
                type: Math.random() > 0.5 ? 'rect' : 'circle',
            });
        }

        var frame;
        function draw() {
            ctx.clearRect(0, 0, canvas.width, canvas.height);
            var alive = false;
            particles.forEach(function (p) {
                p.x += p.vx; p.y += p.vy; p.rot += p.vr; p.vy += 0.09;
                if (p.y > canvas.height - 60) p.opacity -= 0.028;
                if (p.opacity <= 0) return;
                alive = true;
                ctx.save();
                ctx.globalAlpha = Math.max(0, p.opacity);
                ctx.translate(p.x, p.y);
                ctx.rotate(p.rot);
                ctx.fillStyle = p.color;
                if (p.type === 'circle') {
                    ctx.beginPath();
                    ctx.arc(0, 0, p.w / 2, 0, Math.PI * 2);
                    ctx.fill();
                } else {
                    ctx.fillRect(-p.w / 2, -p.h / 2, p.w, p.h);
                }
                ctx.restore();
            });
            if (alive) { frame = requestAnimationFrame(draw); }
            else { if (canvas.parentNode) canvas.remove(); }
        }
        draw();
        setTimeout(function () { cancelAnimationFrame(frame); if (canvas.parentNode) canvas.remove(); }, 5500);
    };

    /* ══════════════════════════════════════════════
       14. AUTO-DETECT SCORE & FIRE EFFECTS
    ══════════════════════════════════════════════ */
    function initScoreEffects() {
        var scoreEl = document.querySelector('.score-pop');

        /* Auto-detect big score element */
        if (!scoreEl) {
            var big = document.querySelector('.text-5xl.font-bold, .text-4xl.font-bold');
            if (big && !big.closest('nav') && !big.closest('header')) {
                big.classList.add('score-pop');
                scoreEl = big;
            }
        }

        if (!scoreEl) return;

        var scoreText = scoreEl.textContent.trim();
        var score = parseFloat(scoreText);
        if (isNaN(score)) return;

        /* Glow ring on score circle */
        scoreEl.classList.add('score-ring-glow');

        // Pháo hoa được gọi trực tiếp từ trang Chitietketqua.cshtml
        // để tránh bắn 2 lần - không tự kích ở đây
    }

    /* ══════════════════════════════════════════════
       15. TIMER WARNING
    ══════════════════════════════════════════════ */
    function initTimerWarning() {
        var timerEl = document.getElementById('timer') ||
            document.querySelector('[id*="timer"],[id*="Timer"]');
        if (!timerEl) return;

        var observer = new MutationObserver(function () {
            var text = timerEl.textContent || '';
            var match = text.match(/(\d+):(\d+)/);
            if (!match) return;
            var totalSec = parseInt(match[1]) * 60 + parseInt(match[2]);
            if (totalSec <= 300) {
                timerEl.classList.add('timer-warning');
                if (totalSec <= 60 && totalSec % 10 === 0) {
                    window.showToast && window.showToast('⏰ Chỉ còn ' + totalSec + ' giây!', 'warning', 2000);
                }
            } else {
                timerEl.classList.remove('timer-warning');
            }
        });
        observer.observe(timerEl, { childList: true, subtree: true, characterData: true });
    }

    /* ══════════════════════════════════════════════
       16. OPTION FEEDBACK (phòng thi)
    ══════════════════════════════════════════════ */
    /* ══════════════════════════════════════════════
   16. OPTION FEEDBACK (phòng thi)
══════════════════════════════════════════════ */
    function initOptionFeedback() {

        // ✅ Nếu là trang phòng thi thì KHÔNG bind hiệu ứng này
        // vì trang thi đã có selectAnswer() xử lý riêng
        if (document.getElementById('mainForm')) return;

        function bindOptions(root) {

            root.querySelectorAll('.option-btn').forEach(function (btn) {

                if (btn._optBound) return;
                btn._optBound = true;

                btn.addEventListener('click', function () {

                    // Chỉ tạo hiệu ứng burst
                    // KHÔNG can thiệp selected class nữa

                    var rect = btn.getBoundingClientRect();

                    spawnBurst(
                        rect.left + rect.width / 2,
                        rect.top + rect.height / 2,
                        '#00288e'
                    );
                });
            });
        }

        bindOptions(document);

        new MutationObserver(function (mutations) {

            mutations.forEach(function (m) {

                m.addedNodes.forEach(function (node) {

                    if (node.nodeType !== 1) return;

                    bindOptions(node);
                });
            });

        }).observe(document.body, {
            childList: true,
            subtree: true
        });
    }

    /* ══════════════════════════════════════════════
       17. HOVER LIFT AUTO-CLASS
    ══════════════════════════════════════════════ */
    function initHoverLift() {
        document.querySelectorAll('.bg-white.rounded-xl, .bg-white.rounded-2xl').forEach(function (el) {
            if (el.closest('.modal-overlay') || el.closest('table') || el.closest('form')) return;
            if (!el.classList.contains('hover-lift') && !el.classList.contains('no-lift')) {
                el.classList.add('hover-lift');
            }
        });
    }

    /* ══════════════════════════════════════════════
       18. DASH CARDS AUTO CLASS
    ══════════════════════════════════════════════ */
    function initDashCards() {
        document.querySelectorAll('.grid.grid-cols-1,.grid.grid-cols-2,.grid.grid-cols-3,.grid.grid-cols-4').forEach(function (grid) {
            if (grid.closest('thead') || grid.closest('table')) return;
            Array.from(grid.children).forEach(function (child) {
                if (!child.classList.contains('dash-card') && child.tagName !== 'TH') {
                    child.classList.add('dash-card');
                }
            });
        });
    }

    /* ══════════════════════════════════════════════
       19. HERO CLASSES
    ══════════════════════════════════════════════ */
    function initHero() {
        var hero = document.querySelector('section.bg-gradient-to-br');
        if (!hero) return;
        var h1 = hero.querySelector('h1');
        var p = hero.querySelector('p');
        var btns = hero.querySelector('.flex.gap-6');
        if (h1) h1.classList.add('hero-title');
        if (p) p.classList.add('hero-sub');
        if (btns) btns.classList.add('hero-btns');
        hero.classList.add('gradient-animated');
    }

    /* ══════════════════════════════════════════════
       20. COUNT-UP STATS
    ══════════════════════════════════════════════ */
    function initCountUp() {
        var items = document.querySelectorAll('.stats-num, [data-count]');
        if (!items.length) {
            document.querySelectorAll('.grid .text-2xl.font-bold, .grid .text-3xl.font-bold').forEach(function (el) {
                el.dataset.countTarget = el.textContent.trim();
                el.classList.add('stats-num');
            });
            items = document.querySelectorAll('.stats-num');
        }
        if (!items.length) return;

        var obs = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (!entry.isIntersecting) return;
                var el = entry.target;
                var raw = (el.dataset.countTarget || el.textContent).trim();
                var suffix = raw.replace(/[\d,.]/g, '');
                var num = parseFloat(raw.replace(/[^\d.]/g, ''));
                if (isNaN(num)) return;
                obs.unobserve(el);

                var start = null, duration = 1200;
                function step(ts) {
                    if (!start) start = ts;
                    var progress = Math.min((ts - start) / duration, 1);
                    var ease = 1 - Math.pow(1 - progress, 3);
                    var current = Math.round(ease * num);
                    el.textContent = (current >= 1000 ? current.toLocaleString('vi-VN') : current) + suffix;
                    if (progress < 1) { requestAnimationFrame(step); }
                    else {
                        el.classList.add('num-bounce');
                        setTimeout(function () { el.classList.remove('num-bounce'); }, 400);
                    }
                }
                requestAnimationFrame(step);
            });
        }, { threshold: 0.5 });

        items.forEach(function (el) {
            if (!el.dataset.countTarget) el.dataset.countTarget = el.textContent.trim();
            obs.observe(el);
        });
    }

    /* ══════════════════════════════════════════════
       21. PROGRESS BAR ANIMATE
    ══════════════════════════════════════════════ */
    function initProgressBars() {
        document.querySelectorAll('[class*="progress"], .progress-fill').forEach(function (bar) {
            var width = bar.style.width || bar.getAttribute('data-width');
            if (!width) return;
            bar.classList.add('progress-fill');
            bar.style.width = '0';
            setTimeout(function () { bar.style.width = width; }, 200);
        });
    }

    /* ══════════════════════════════════════════════
       22. EXAM ROOM — question transition
    ══════════════════════════════════════════════ */
    function initExamRoom() {
        document.querySelectorAll('[onclick*="goToQuestion"],[onclick*="nextQuestion"],[onclick*="prevQuestion"]').forEach(function (btn) {
            btn.addEventListener('click', function () {
                var qArea = document.querySelector('#question-area,.question-area');
                if (qArea) {
                    qArea.classList.remove('question-animate');
                    void qArea.offsetWidth;
                    qArea.classList.add('question-animate');
                }
            });
        });
    }

    /* ══════════════════════════════════════════════
       23. FLOATING BACKGROUND PARTICLES
    ══════════════════════════════════════════════ */
    function initFloatingParticles() {
        /* Tắt hoàn toàn trên trang phòng thi — detect bằng nhiều selector */
        if (document.querySelector('#mainForm, #timerDisplay, #timerBox, .option-btn, #question-area, #timer')) return;

        var bg = document.createElement('div');
        bg.className = 'particle-bg';
        document.body.insertBefore(bg, document.body.firstChild);

        for (var i = 0; i < 12; i++) {
            var span = document.createElement('span');
            var size = 20 + Math.random() * 60;
            span.style.cssText = [
                'width:' + size + 'px;',
                'height:' + size + 'px;',
                'left:' + (Math.random() * 100) + '%;',
                'animation-duration:' + (8 + Math.random() * 14) + 's;',
                'animation-delay:' + (-(Math.random() * 12)) + 's;',
                'opacity:' + (0.3 + Math.random() * 0.5) + ';',
            ].join('');
            bg.appendChild(span);
        }
    }

    /* ══════════════════════════════════════════════
       INIT ALL
    ══════════════════════════════════════════════ */
    function init() {
        initClickBurst();
        initScrollReveal();
        initNavbarScroll();
        initRipple();
        initMagneticButtons();
        initTiltCards();
        initHoverLift();
        initPageTransition();
        initToast();
        initModalAnimate();
        initScoreEffects();
        initTimerWarning();
        initOptionFeedback();
        initDashCards();
        initHero();
        initCountUp();
        initProgressBars();
        initExamRoom();
        initFloatingParticles();
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }

})();