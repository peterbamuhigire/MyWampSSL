using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;

namespace MyWampSSL
{
    /// <summary>
    /// Lightweight runtime localization. English is the default; French is bundled.
    /// Strings are looked up by key; switching language raises <see cref="LanguageChanged"/>
    /// so already-open forms can re-apply their text in place without being recreated.
    /// </summary>
    public static class Loc
    {
        public const string English = "en";
        public const string French = "fr";

        /// <summary>Raised on the UI thread whenever the active language changes.</summary>
        public static event Action? LanguageChanged;

        private static string _lang = English;
        public static string CurrentLanguage => _lang;

        private static string PrefFile => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "WampSSL", "language.txt");

        /// <summary>Load the saved language preference. Call once at startup.</summary>
        public static void Init()
        {
            try
            {
                if (File.Exists(PrefFile))
                {
                    string saved = File.ReadAllText(PrefFile).Trim().ToLowerInvariant();
                    if (saved == French || saved == English)
                        _lang = saved;
                }
            }
            catch { /* fall back to English */ }
            ApplyCulture();
        }

        /// <summary>Switch language, persist the choice, and notify open forms.</summary>
        public static void SetLanguage(string code)
        {
            code = code == French ? French : English;
            if (code == _lang) return;
            _lang = code;
            ApplyCulture();
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(PrefFile)!);
                File.WriteAllText(PrefFile, _lang);
            }
            catch { /* preference persistence is best-effort */ }
            LanguageChanged?.Invoke();
        }

        private static void ApplyCulture()
        {
            var culture = new CultureInfo(_lang == French ? "fr-FR" : "en-US");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
        }

        /// <summary>Translate a key for the current language. Falls back to English, then the key itself.</summary>
        public static string T(string key)
        {
            var table = _lang == French ? Fr : En;
            if (table.TryGetValue(key, out var value)) return value;
            if (En.TryGetValue(key, out var fallback)) return fallback;
            return key;
        }

        /// <summary>Translate a format-string key and fill in the arguments for the current culture.</summary>
        public static string F(string key, params object?[] args) => string.Format(T(key), args);

        private static readonly Dictionary<string, string> En = new()
        {
            ["app.title"]           = "WAMP SSL Automator",
            ["group.config"]        = "Configuration",
            ["label.wampPath"]      = "WAMP Path:",
            ["label.apacheVer"]     = "Apache Version:",
            ["group.domains"]       = "Domains",
            ["col.domain"]          = "Domain Name",
            ["col.docRoot"]         = "Document Root",
            ["btn.addDomain"]       = "Add Domain",
            ["btn.removeDomain"]    = "Remove Selected",
            ["btn.generate"]        = "Generate SSL Configuration",
            ["dlg.addDomain.title"] = "Add Domain",
            ["dlg.domainName"]      = "Domain Name:",
            ["dlg.docRoot"]         = "Document Root:",
            ["btn.ok"]              = "OK",
            ["btn.cancel"]          = "Cancel",
            ["msg.validationTitle"] = "Validation Error",
            ["msg.invalidWamp"]     = "Please select a valid WAMP path.",
            ["msg.noDomains"]       = "Add at least one domain.",
            ["msg.noApacheVer"]     = "Could not detect Apache version from WAMP path.",
            ["msg.noVhosts"]        = "Apache vhosts file not found:",
            ["msg.opensslTitle"]    = "OpenSSL Not Found",
            ["msg.opensslMissing"]  = "openssl.exe not found in WAMP, PATH, or common install locations.",
            ["msg.invalidDomain"]   = "Invalid domain name. Only letters, numbers, dots, and hyphens are allowed.",
            ["msg.invalidDocRoot"]  = "Please select a valid document root folder.",
            ["tip.language"]        = "Language",

            // --- pipeline log lines ---
            ["log.openssl"]            = "openssl: {0}",
            ["log.vhosts"]             = "vhosts:  {0}",
            ["log.sslDir"]             = "sslDir:  {0}",
            ["log.service"]            = "service: {0}",
            ["log.serviceNotFound"]    = "(not found — Apache restart will be skipped)",
            ["log.backedUpVhosts"]     = "Backed up vhosts -> {0}",
            ["log.backedUpHosts"]      = "Backed up hosts -> {0}",
            ["log.mergedVhosts"]       = "Merged vhosts -> {0}",
            ["log.validating"]         = "Validating Apache config (httpd -t)...",
            ["log.httpdResult"]        = "httpd -t: {0}",
            ["log.serviceNotFoundManual"] = "Service not found — restart Apache manually from the WAMP tray.",
            ["log.httpsWarn"]          = "WARNING: {0} domain(s) did not respond over HTTPS:",
            ["log.httpsFailLine"]      = "  {0}: {1}",
            ["log.httpsCheckApp"]      = "(config is in place but check Apache error.log and your app)",
            ["log.done"]               = "DONE.",
            ["log.error"]              = "ERROR: {0}",
            ["log.inner"]              = "  Inner: {0}",
            ["log.rollingBack"]        = "Rolling back...",
            ["log.restored"]           = "  Restored {0}",
            ["log.rollbackComplete"]   = "Rollback complete.",
            ["log.rollbackFailed"]     = "Rollback FAILED: {0}",
            ["log.manualRestore"]      = "Manual restore: copy {0} over {1}, copy {2} over {3}.",
            ["log.ca.exists"]          = "Root CA already exists",
            ["log.ca.generating"]      = "Generating Root CA at {0}",
            ["log.wrote"]              = "Wrote {0}",
            ["log.ca.trusted"]         = "Root CA already trusted (thumbprint {0})",
            ["log.ca.installing"]      = "Installing Root CA into LocalMachine\\Root",
            ["log.cert.valid"]         = "Certificate for {0} still valid until {1} — skipping",
            ["log.cert.issuing"]       = "Issuing certificate for {0}",
            ["log.svc.stopping"]       = "Stopping {0}…",
            ["log.svc.stopped"]        = "Stopped.",
            ["log.svc.starting"]       = "Starting {0}…",
            ["log.svc.running"]        = "Running.",
            ["log.hosts.removed"]      = "Hosts file: removed existing WampSSL block",
            ["log.hosts.oneMarker"]    = "Hosts file: WARNING — found only one of the BEGIN/END markers; leaving existing content intact and appending a fresh block",
            ["log.hosts.noPrior"]      = "Hosts file: no prior WampSSL block found",
            ["log.hosts.skipNull"]     = "Hosts file: WARNING — skipping null domain entry",
            ["log.hosts.skipEmpty"]    = "Hosts file: WARNING — skipping empty domain entry",
            ["log.hosts.skipInvalid"]  = "Hosts file: WARNING — skipping invalid domain '{0}'",
            ["log.hosts.added"]        = "Hosts file: added {0} entries",
            ["log.verify.start"]       = "Verifying HTTPS for {0} domain(s)...",
            ["log.verify.ok"]          = "  {0}: HTTP {1}",
            ["log.verify.fail"]        = "  {0}: FAIL — {1}",
            ["log.verify.result"]      = "Verification: {0}/{1} OK",
        };

        private static readonly Dictionary<string, string> Fr = new()
        {
            ["app.title"]           = "WAMP SSL Automator",
            ["group.config"]        = "Configuration",
            ["label.wampPath"]      = "Chemin WAMP :",
            ["label.apacheVer"]     = "Version d'Apache :",
            ["group.domains"]       = "Domaines",
            ["col.domain"]          = "Nom de domaine",
            ["col.docRoot"]         = "Racine du site",
            ["btn.addDomain"]       = "Ajouter un domaine",
            ["btn.removeDomain"]    = "Supprimer la sélection",
            ["btn.generate"]        = "Générer la configuration SSL",
            ["dlg.addDomain.title"] = "Ajouter un domaine",
            ["dlg.domainName"]      = "Nom de domaine :",
            ["dlg.docRoot"]         = "Racine du site :",
            ["btn.ok"]              = "OK",
            ["btn.cancel"]          = "Annuler",
            ["msg.validationTitle"] = "Erreur de validation",
            ["msg.invalidWamp"]     = "Veuillez sélectionner un chemin WAMP valide.",
            ["msg.noDomains"]       = "Ajoutez au moins un domaine.",
            ["msg.noApacheVer"]     = "Impossible de détecter la version d'Apache à partir du chemin WAMP.",
            ["msg.noVhosts"]        = "Fichier vhosts d'Apache introuvable :",
            ["msg.opensslTitle"]    = "OpenSSL introuvable",
            ["msg.opensslMissing"]  = "openssl.exe introuvable dans WAMP, le PATH ou les emplacements d'installation habituels.",
            ["msg.invalidDomain"]   = "Nom de domaine invalide. Seuls les lettres, chiffres, points et tirets sont autorisés.",
            ["msg.invalidDocRoot"]  = "Veuillez sélectionner un dossier racine valide.",
            ["tip.language"]        = "Langue",

            // --- lignes du journal de la procédure ---
            ["log.openssl"]            = "openssl : {0}",
            ["log.vhosts"]             = "vhosts :  {0}",
            ["log.sslDir"]             = "dossier SSL :  {0}",
            ["log.service"]            = "service : {0}",
            ["log.serviceNotFound"]    = "(introuvable — le redémarrage d'Apache sera ignoré)",
            ["log.backedUpVhosts"]     = "Sauvegarde de vhosts -> {0}",
            ["log.backedUpHosts"]      = "Sauvegarde du fichier hosts -> {0}",
            ["log.mergedVhosts"]       = "Fusion de vhosts -> {0}",
            ["log.validating"]         = "Validation de la configuration Apache (httpd -t)...",
            ["log.httpdResult"]        = "httpd -t : {0}",
            ["log.serviceNotFoundManual"] = "Service introuvable — redémarrez Apache manuellement depuis la barre d'état WAMP.",
            ["log.httpsWarn"]          = "AVERTISSEMENT : {0} domaine(s) n'ont pas répondu en HTTPS :",
            ["log.httpsFailLine"]      = "  {0} : {1}",
            ["log.httpsCheckApp"]      = "(la configuration est en place, mais vérifiez le journal error.log d'Apache et votre application)",
            ["log.done"]               = "TERMINÉ.",
            ["log.error"]              = "ERREUR : {0}",
            ["log.inner"]              = "  Interne : {0}",
            ["log.rollingBack"]        = "Restauration en cours...",
            ["log.restored"]           = "  Restauré {0}",
            ["log.rollbackComplete"]   = "Restauration terminée.",
            ["log.rollbackFailed"]     = "ÉCHEC de la restauration : {0}",
            ["log.manualRestore"]      = "Restauration manuelle : copiez {0} vers {1}, copiez {2} vers {3}.",
            ["log.ca.exists"]          = "La CA racine existe déjà",
            ["log.ca.generating"]      = "Génération de la CA racine dans {0}",
            ["log.wrote"]              = "Écrit {0}",
            ["log.ca.trusted"]         = "CA racine déjà approuvée (empreinte {0})",
            ["log.ca.installing"]      = "Installation de la CA racine dans LocalMachine\\Root",
            ["log.cert.valid"]         = "Le certificat pour {0} est encore valide jusqu'au {1} — ignoré",
            ["log.cert.issuing"]       = "Émission du certificat pour {0}",
            ["log.svc.stopping"]       = "Arrêt de {0}…",
            ["log.svc.stopped"]        = "Arrêté.",
            ["log.svc.starting"]       = "Démarrage de {0}…",
            ["log.svc.running"]        = "En cours d'exécution.",
            ["log.hosts.removed"]      = "Fichier hosts : bloc WampSSL existant supprimé",
            ["log.hosts.oneMarker"]    = "Fichier hosts : AVERTISSEMENT — un seul des marqueurs BEGIN/END trouvé ; contenu existant conservé et nouveau bloc ajouté",
            ["log.hosts.noPrior"]      = "Fichier hosts : aucun bloc WampSSL préexistant trouvé",
            ["log.hosts.skipNull"]     = "Fichier hosts : AVERTISSEMENT — entrée de domaine nulle ignorée",
            ["log.hosts.skipEmpty"]    = "Fichier hosts : AVERTISSEMENT — entrée de domaine vide ignorée",
            ["log.hosts.skipInvalid"]  = "Fichier hosts : AVERTISSEMENT — domaine invalide ignoré « {0} »",
            ["log.hosts.added"]        = "Fichier hosts : {0} entrées ajoutées",
            ["log.verify.start"]       = "Vérification HTTPS pour {0} domaine(s)...",
            ["log.verify.ok"]          = "  {0} : HTTP {1}",
            ["log.verify.fail"]        = "  {0} : ÉCHEC — {1}",
            ["log.verify.result"]      = "Vérification : {0}/{1} OK",
        };
    }
}
