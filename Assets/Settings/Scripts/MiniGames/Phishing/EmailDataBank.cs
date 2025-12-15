using System.Collections.Generic;

[System.Serializable]
public class EmailData
{
    public string from;
    public string subject;
    public string link;
    public bool isPhishing;
    public string hint;
}

public static class EmailBank
{
    public static List<EmailData> Generate(int n)
    {
        var list = new List<EmailData>();

        // --- Exemples initiaux (garde ton style simple) ---
        list.Add(new EmailData{ from="support@paaypal.com", subject="Votre compte sera fermé !", link="paaypal-secure.example", isPhishing=true,  hint="Domaine trompeur + urgence" });
        list.Add(new EmailData{ from="it@universite.edu",    subject="Maintenance planifiée",      link="intranet.universite.edu",    isPhishing=false, hint="Domaine légitime" });
        list.Add(new EmailData{ from="aramex@livraison.example", subject="Frais à payer",          link="bit.ly/xxxxx",               isPhishing=true,  hint="Lien raccourci + paiement" });

        // --- Finance / Banques ---
        list.Add(new EmailData{ from="alerte@ma-banque.fr", subject="Connexion inhabituelle détectée", link="ma-banque.fr/securite", isPhishing=false, hint="Canal officiel" });
        list.Add(new EmailData{ from="support@bnq-securite.com", subject="Votre compte sera suspendu",  link="bnq-securite.com/reactiver", isPhishing=true, hint="Domaine inconnu imitant la banque" });
        list.Add(new EmailData{ from="service@visa-securisee.com", subject="Refus de paiement", link="visa-securisee.com/confirm", isPhishing=true, hint="Domaine lookalike non officiel" });

        // --- Plateformes / Abonnements ---
        list.Add(new EmailData{ from="facturation@spotify.com", subject="Reçu de votre abonnement", link="spotify.com/billing", isPhishing=false, hint="Flux légitime" });
        list.Add(new EmailData{ from="billing@spotifys-verify.com", subject="Mise à jour requise", link="spotifys-verify.com/pay", isPhishing=true, hint="Orthographe trompeuse du domaine" });
        list.Add(new EmailData{ from="account@netflix.com", subject="Nouveau device connecté", link="netflix.com/account", isPhishing=false, hint="Domaine officiel" });
        list.Add(new EmailData{ from="securite@netflx-support.help", subject="Votre compte sera fermé aujourd'hui", link="netflx-support.help/login", isPhishing=true, hint="‘netflx’ + TLD inhabituel" });

        // --- Colis / Livraison ---
        list.Add(new EmailData{ from="no-reply@laposte.fr", subject="Votre colis est prêt", link="laposte.fr/suivi", isPhishing=false, hint="Service officiel" });
        list.Add(new EmailData{ from="suivi@la-poste-paiement.com", subject="Frais de douane impayés", link="la-poste-paiement.com/regulariser", isPhishing=true, hint="Paiement externe suspect" });
        list.Add(new EmailData{ from="notifications@dhl.com", subject="Tentative de livraison échouée", link="dhl.com/track", isPhishing=false, hint="Tracking légitime" });
        list.Add(new EmailData{ from="tracking@dhl-express-fees.cc", subject="Pénalité 1,99€ à régler", link="dhl-express-fees.cc/pay", isPhishing=true, hint="TLD exotique + petit paiement" });

        // --- Université / Éducation ---
        list.Add(new EmailData{ from="jobs@universite.edu", subject="Stage informatique – confirmation", link="universite.edu/careers", isPhishing=false, hint="Adresse institutionnelle" });
        list.Add(new EmailData{ from="it-support@univ-accounts.net", subject="Réinitialisez votre ENT", link="univ-accounts.net/reset", isPhishing=true, hint=".net externe à l’université" });
        list.Add(new EmailData{ from="bourse@campus.gouv.fr", subject="Notification de bourse", link="campus.gouv.fr/aides", isPhishing=false, hint="Domaine gouvernemental" });
        list.Add(new EmailData{ from="crous@campus-g0uv.fr", subject="Versement bloqué – action requise", link="campus-g0uv.fr/login", isPhishing=true, hint="Typosquatting (o→0)" });

        // --- Entreprise / IT ---
        list.Add(new EmailData{ from="it-helpdesk@entreprise.com", subject="Maintenance ce soir 22h", link="intra.entreprise.com/it", isPhishing=false, hint="Intranet connu" });
        list.Add(new EmailData{ from="helpdesk@entreprise-reset.com", subject="Réinitialisation urgente", link="entreprise-reset.com", isPhishing=true, hint="Domaine externe non officiel" });
        list.Add(new EmailData{ from="noreply@microsoft.com", subject="Connexion depuis un nouvel emplacement", link="microsoft.com/security", isPhishing=false, hint="Domaine Microsoft" });
        list.Add(new EmailData{ from="security@micro-soft-login.com", subject="MFA expirée – renouvelez", link="micro-soft-login.com", isPhishing=true, hint="Domaine factice ‘micro-soft-login’" });

        // --- Stockage / Partage fichiers ---
        list.Add(new EmailData{ from="no-reply@dropbox.com", subject="Un fichier vous a été partagé", link="dropbox.com/s/file", isPhishing=false, hint="Lien officiel" });
        list.Add(new EmailData{ from="share@dropbox-secure.link", subject="Document confidentiel en attente", link="dropbox-secure.link/open", isPhishing=true, hint="Domaine non officiel + incitation login" });
        list.Add(new EmailData{ from="drive-shares-noreply@google.com", subject="Vous avez reçu un fichier", link="drive.google.com/file", isPhishing=false, hint="Google Drive authentique" });
        list.Add(new EmailData{ from="notify@googledrive-secure.co", subject="Votre document a expiré", link="googledrive-secure.co", isPhishing=true, hint="Mélange de marque + domaine externe" });

        // --- Impôts / Administration ---
        list.Add(new EmailData{ from="ne-pas-repondre@impots.gouv.fr", subject="Avis de situation", link="impots.gouv.fr", isPhishing=false, hint="Domaine gouv" });
        list.Add(new EmailData{ from="impots@direction-fiscale.net", subject="Remboursement disponible : 148,32€", link="direction-fiscale.net/remb", isPhishing=true, hint=".net non officiel + appât remboursement" });

        // --- Commerce en ligne ---
        list.Add(new EmailData{ from="service@amazon.fr", subject="Facture de votre commande", link="amazon.fr/your-orders", isPhishing=false, hint="Portail officiel" });
        list.Add(new EmailData{ from="support@amaz0n-verification.eu", subject="Compte limité", link="amaz0n-verification.eu", isPhishing=true, hint="‘amaz0n’ avec zéro + .eu" });

        // --- Divers ---
        list.Add(new EmailData{ from="no-reply@apple.com", subject="Votre identifiant a été utilisé", link="appleid.apple.com", isPhishing=false, hint="Lien Apple officiel" });
        list.Add(new EmailData{ from="security@apple-id-confirm.com", subject="Votre identifiant sera verrouillé", link="apple-id-confirm.com", isPhishing=true, hint="Domaine externe imitant Apple" });
        list.Add(new EmailData{ from="promo@boutique.fr", subject="-20% sur votre prochaine commande", link="boutique.fr/offres", isPhishing=false, hint="Promotion classique" });
        list.Add(new EmailData{ from="cadeau@tirage-gagnant.cc", subject="Vous avez gagné un iPhone !", link="tirage-gagnant.cc/claim", isPhishing=true, hint="Trop beau pour être vrai + TLD exotique" });

        // --- Compléter jusqu'à n ---
        for (int i = list.Count; i < n; i++)
        {
            list.Add(new EmailData{
                from = "news@security.example",
                subject = "Conseils cybersécurité",
                link = "security.example",
                isPhishing = false,
                hint = "Contenu informatif"
            });
        }

        return list;
    }
}
