// H4 Better Xbox - UA nativo do One S, sem spoof. ES5 p/ WebView antigo.
(function(){
 if(window.__h4betterXbox)return; window.__h4betterXbox=1;
 var d=document.createElement('div');
 d.style.cssText='position:fixed;right:18px;bottom:18px;z-index:2147483647;background:rgba(5,7,13,.92);color:#e8eefc;border:2px solid #22ff88;border-radius:14px;padding:12px 16px;font-family:sans-serif;font-size:15px';
 d.innerHTML='<b style="color:#22ff88">H4 Better</b> Xbox<br><span style="font-size:12px;color:#9fb3d8">'+navigator.userAgent+'</span>';
 document.body.appendChild(d);
 setTimeout(function(){d.style.opacity='0.35';},6000);
 d.onclick=function(){d.style.opacity=d.style.opacity==='1'?'0.35':'1';};
})();
