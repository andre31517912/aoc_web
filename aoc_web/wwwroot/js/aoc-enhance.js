/* AOC Enhance — particles (cursor-reactive) + reveals + count-up + marquee + nav + tilt + back-to-top
   No dependencies. Runs on every page load. Respects prefers-reduced-motion and touch. */
(function(){
  'use strict';
  var REDUCE = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  var HOVER  = window.matchMedia && window.matchMedia('(hover: hover)').matches;

  function initParticles(host){
    if(host.dataset.pInit) return; host.dataset.pInit='1';
    var canvas=document.createElement('canvas'); canvas.className='aoc-particles-canvas'; canvas.setAttribute('aria-hidden','true');
    host.insertBefore(canvas, host.firstChild);
    var ctx=canvas.getContext('2d');
    var dpr=Math.max(1,Math.min(window.devicePixelRatio||1,2)); var w=0,h=0,parts=[],raf=null,visible=true;
    var colorBase=host.getAttribute('data-particle-color')||'rgba(125,168,255,';
    var linkDist=parseFloat(host.getAttribute('data-particle-link'))||130;
    var density=parseFloat(host.getAttribute('data-particle-density'))||0.00009;
    var mouse={x:null,y:null};
    var touchClearTimer=null;
    function build(){var r=host.getBoundingClientRect();w=r.width;h=r.height;if(!w||!h){parts=[];return;}
      canvas.width=w*dpr;canvas.height=h*dpr;canvas.style.width=w+'px';canvas.style.height=h+'px';ctx.setTransform(dpr,0,0,dpr,0,0);
      var t=Math.max(16,Math.min(110,Math.round(w*h*density)));parts=[];
      for(var i=0;i<t;i++)parts.push({x:Math.random()*w,y:Math.random()*h,vx:(Math.random()-.5)*.35,vy:(Math.random()-.5)*.35,r:Math.random()*1.6+.6});}
    function draw(anim){if(!w||!h)return;ctx.clearRect(0,0,w,h);var i,a,b,p;
      for(i=0;i<parts.length;i++){p=parts[i];
        if(anim){
          if(mouse.x!=null){var rdx=p.x-mouse.x,rdy=p.y-mouse.y,rd=Math.sqrt(rdx*rdx+rdy*rdy);if(rd<120&&rd>0.1){var f=(120-rd)/120*0.15;p.vx-=rdx/rd*f;p.vy-=rdy/rd*f;}}
          p.x+=p.vx;p.y+=p.vy;p.vx*=0.992;p.vy*=0.992;
          var sp=Math.sqrt(p.vx*p.vx+p.vy*p.vy);
          if(sp<0.20){var an=Math.random()*6.2832;p.vx+=Math.cos(an)*0.06;p.vy+=Math.sin(an)*0.06;}else if(sp>1.4){p.vx*=1.4/sp;p.vy*=1.4/sp;}
          if(p.x<0||p.x>w)p.vx*=-1;if(p.y<0||p.y>h)p.vy*=-1;p.x=Math.max(0,Math.min(w,p.x));p.y=Math.max(0,Math.min(h,p.y));
        }
        ctx.beginPath();ctx.arc(p.x,p.y,p.r,0,6.2832);ctx.fillStyle=colorBase+'0.85)';ctx.fill();}
      for(a=0;a<parts.length;a++)for(b=a+1;b<parts.length;b++){var dx=parts[a].x-parts[b].x,dy=parts[a].y-parts[b].y,d=Math.sqrt(dx*dx+dy*dy);
        if(d<linkDist){ctx.beginPath();ctx.moveTo(parts[a].x,parts[a].y);ctx.lineTo(parts[b].x,parts[b].y);ctx.strokeStyle=colorBase+(0.18*(1-d/linkDist)).toFixed(3)+')';ctx.lineWidth=1;ctx.stroke();}}
      if(mouse.x!=null){var L=linkDist*1.5;for(i=0;i<parts.length;i++){var mdx=parts[i].x-mouse.x,mdy=parts[i].y-mouse.y,mdd=Math.sqrt(mdx*mdx+mdy*mdy);
        if(mdd<L){ctx.beginPath();ctx.moveTo(parts[i].x,parts[i].y);ctx.lineTo(mouse.x,mouse.y);ctx.strokeStyle=colorBase+(0.38*(1-mdd/L)).toFixed(3)+')';ctx.lineWidth=1;ctx.stroke();}}}
    }
    function loop(){draw(true);raf=requestAnimationFrame(loop);}
    function start(){if(!raf&&visible&&!REDUCE&&parts.length)raf=requestAnimationFrame(loop);}
    function stop(){if(raf){cancelAnimationFrame(raf);raf=null;}}
    function clearPointer(){mouse.x=mouse.y=null;host.classList.remove('cursor-on');}
    function setPointer(clientX,clientY,sticky){
      var r=host.getBoundingClientRect();
      mouse.x=clientX-r.left;mouse.y=clientY-r.top;
      host.style.setProperty('--mx',mouse.x+'px');host.style.setProperty('--my',mouse.y+'px');
      host.classList.add('cursor-on');
      clearTimeout(touchClearTimer);
      if(!sticky){touchClearTimer=setTimeout(clearPointer,700);}
    }
    if(!REDUCE){
      host.addEventListener('pointermove',function(e){
        var isTouchLike=(e.pointerType==='touch'||e.pointerType==='pen');
        if(HOVER&&!isTouchLike){setPointer(e.clientX,e.clientY,true);}
        else if(isTouchLike){setPointer(e.clientX,e.clientY,false);}
      });
      host.addEventListener('pointerdown',function(e){if(e.pointerType==='touch'||e.pointerType==='pen'){setPointer(e.clientX,e.clientY,false);}});
      host.addEventListener('touchstart',function(e){var t=e.touches&&e.touches[0];if(t){setPointer(t.clientX,t.clientY,false);}}, {passive:true});
      host.addEventListener('touchmove',function(e){var t=e.touches&&e.touches[0];if(t){setPointer(t.clientX,t.clientY,false);}}, {passive:true});
      if(HOVER)host.addEventListener('pointerleave',clearPointer);
      host.addEventListener('touchend',function(){clearTimeout(touchClearTimer);touchClearTimer=setTimeout(clearPointer,220);});
      host.addEventListener('touchcancel',clearPointer);
    }
    build();if(REDUCE)draw(false);else start();
    if('ResizeObserver'in window)new ResizeObserver(function(){build();if(REDUCE)draw(false);else{stop();start();}}).observe(host);
    if('IntersectionObserver'in window&&!REDUCE)new IntersectionObserver(function(e){visible=e[0].isIntersecting;visible?start():stop();},{threshold:0}).observe(host);
  }

  var revealIO=null;
  function setupReveals(){
    var els=document.querySelectorAll('.card:not(.ind-card),.outcome,.featc,.mini,.statcard,.roadmap,.art-card');
    if(!revealIO){revealIO=new IntersectionObserver(function(en){en.forEach(function(x){if(x.isIntersecting){x.target.classList.add('in');revealIO.unobserve(x.target);}});},{threshold:.12,rootMargin:'0px 0px -40px 0px'});}
    els.forEach(function(el,i){el.classList.add('reveal');el.style.transitionDelay=((i%8)*70)+'ms';revealIO.observe(el);});
  }
  function countUp(){
    document.querySelectorAll('.statnum').forEach(function(el){
      if(el.dataset.done)return;var m=el.textContent.trim().match(/^(\D*)(\d+)(\D*)$/);if(!m)return;
      var pre=m[1],target=+m[2],suf=m[3];el.dataset.done='1';
      if(REDUCE){el.textContent=pre+target+suf;return;}
      var dur=1100,start=null;function fr(ts){if(!start)start=ts;var p=Math.min((ts-start)/dur,1);el.textContent=pre+Math.floor(p*target)+suf;if(p<1)requestAnimationFrame(fr);else el.textContent=pre+target+suf;}requestAnimationFrame(fr);
    });
  }
  function initTilt(){
    if(!HOVER||REDUCE)return;
    document.querySelectorAll('.svc,.soft:not(.ind-card),.outcome,.featc,.mini,.art-card').forEach(function(el){
      if(el.dataset.tilt)return;el.dataset.tilt='1';
      el.addEventListener('pointermove',function(e){var r=el.getBoundingClientRect();var px=(e.clientX-r.left)/r.width-0.5,py=(e.clientY-r.top)/r.height-0.5;el.style.transform='perspective(720px) rotateX('+(-py*5).toFixed(2)+'deg) rotateY('+(px*5).toFixed(2)+'deg) translateY(-4px)';});
      el.addEventListener('pointerleave',function(){el.style.transform='';});
    });
  }
  function initMarquee(){
    document.querySelectorAll('.ind-marq').forEach(function(box){
      var track=box.querySelector('.ind-track');
      if(!track||box.dataset.init)return;
      box.dataset.init='1';

      // Duplicate cards once to create a seamless loop.
      track.innerHTML+=track.innerHTML;

      var paused=false,raf=null;
      function half(){return track.scrollWidth/2;}
      function tick(){
        if(!paused){
          box.scrollLeft+=0.5;
          var h=half();
          if(h>0&&box.scrollLeft>=h)box.scrollLeft-=h;
        }
        raf=requestAnimationFrame(tick);
      }

      requestAnimationFrame(function(){
        requestAnimationFrame(function(){raf=requestAnimationFrame(tick);});
      });

      function pause(){paused=true;}
      function resume(){paused=false;}
      box.addEventListener('mouseenter',pause);
      box.addEventListener('mouseleave',resume);
      box.addEventListener('focusin',pause);
      box.addEventListener('focusout',resume);

      var t;
      function nudge(){
        paused=true;
        box.classList.add('user');
        clearTimeout(t);
        t=setTimeout(function(){
          paused=false;
          box.classList.remove('user');
        },1500);
      }
      box.addEventListener('wheel',nudge,{passive:true});
      box.addEventListener('touchstart',nudge,{passive:true});
      box.addEventListener('pointerdown',nudge);

      document.addEventListener('visibilitychange',function(){
        if(document.hidden) paused=true;
      });
    });
  }
  function initNav(){
    var nav=document.querySelector('.aoc-navbar');
    if(nav){var s=function(){nav.classList.toggle('aoc-navbar--scrolled',window.scrollY>8);};s();window.addEventListener('scroll',s,{passive:true});}
    var btn=document.createElement('button');btn.className='aoc-to-top';btn.type='button';btn.setAttribute('aria-label','Back to top');btn.innerHTML='&#8593;';document.body.appendChild(btn);
    btn.addEventListener('click',function(){window.scrollTo({top:0,behavior:REDUCE?'auto':'smooth'});});
    var tt=function(){btn.classList.toggle('is-visible',window.scrollY>600);};tt();window.addEventListener('scroll',tt,{passive:true});
  }
  function boot(){
    document.querySelectorAll('.aoc-particles-host').forEach(initParticles);
    setupReveals();countUp();initTilt();initMarquee();initNav();
  }
  if(document.readyState!=='loading')boot();else document.addEventListener('DOMContentLoaded',boot);
})();