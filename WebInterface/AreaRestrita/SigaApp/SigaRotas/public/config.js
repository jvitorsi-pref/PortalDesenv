/* ==========================================================================
   public/config.js — Configuração declarativa da integração Web / WebForms
   --------------------------------------------------------------------------
   Não armazene segredos neste arquivo. Em produção atrás do IIS/WebForms,
   `proxyPath` aponta para o handler ASP.NET de mesma origem (`ApiProxy.ashx`),
   que encaminha `/api/*` ao servidor Node.js em loopback (iniciando-o
   automaticamente se necessário). Caso o servidor não possua Node.js,
   `allowLocalFallback: true` e `wfsProxy: '../WfsProxy.ashx'` garantem o
   funcionamento transparente via ASP.NET + snapshot local.
   ========================================================================== */
(function () {
  var atual = window.__SIGA_CONFIG__ && typeof window.__SIGA_CONFIG__ === 'object'
    ? window.__SIGA_CONFIG__
    : {};
  window.__SIGA_CONFIG__ = Object.assign(
    {
      apiBase: '',
      proxyPath: '../ApiProxy.ashx',
      campoProxyPath: '../SigaRotasCampo.ashx',
      wfsProxy: '../WfsProxy.ashx',
      allowLocalFallback: true,
    },
    atual,
  );
})();
