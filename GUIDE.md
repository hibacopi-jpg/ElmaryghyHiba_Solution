# Guide du projet ZONE 7

Projet de fin de module .NET - Hiba Elmaryghy, EMSI, 4IIR - Formateur : Said Wahid

ZONE 7 est une salle de sport. Le projet contient trois parties :

- le **site public** : activités, horaires, tarifs, contact ;
- l'**espace gérant** : adhérents, abonnements, paiements, scanner, paramètres ;
- l'**espace adhérent** : son QR Code, son abonnement, ses paiements, ses entrées.

Toutes les données sont dans SQL Server. Rien n'est gardé dans le navigateur.

## Sommaire

1. [Lancer le projet](#1-lancer-le-projet)
2. [Les comptes de démonstration](#2-les-comptes-de-démonstration)
3. [Les dossiers](#3-les-dossiers)
4. [Les fichiers importants](#4-les-fichiers-importants)
5. [Le parcours d'une requête : un scan](#5-le-parcours-dune-requête--un-scan)
6. [Les tables et les relations](#6-les-tables-et-les-relations)
7. [La règle d'accès](#7-la-règle-daccès)
8. [Démonstration de 5 minutes](#8-démonstration-de-5-minutes)
9. [15 questions du formateur](#9-15-questions-du-formateur)
10. [Tests, limites et choix](#10-tests-limites-et-choix)

---

## 1. Lancer le projet

### Avec Visual Studio

1. Ouvrez `ElmaryghyHiba_Solution.slnx`.
2. À côté du bouton vert, choisissez le profil **https**.
3. Appuyez sur **F5**.

### Avec un terminal

Dans le dossier `ElmaryghyHiba_MVC` :

```powershell
dotnet run --launch-profile https
```

L'adresse est `https://localhost:7223`.

### Et la base ?

Elle s'appelle `DB_ElmaryghyHiba`, sur SQL Server LocalDB.

Au démarrage, l'application applique elle-même les migrations manquantes. Elle ajoute les données de démonstration seulement si les tables sont vides. Vos données ne sont jamais effacées.

Pour montrer la commande au formateur, dans la Console du Gestionnaire de package :

```powershell
Update-Database
```

---

## 2. Les comptes de démonstration

| Qui | Identifiant | Mot de passe |
|---|---|---|
| Gérant | `gerant@zone7.ma` | `Zone7@2026` |
| Youssef Benali, abonnement actif | `0612345678` | `Membre@2026` |
| Abdelilah Mansouri, abonnement expiré | `0660851327` | `Membre@2026` |
| Amine El Fassi, paiement en attente | `0667284155` | `Membre@2026` |
| Loubna Hajji, abonnement suspendu | `0618427390` | `Membre@2026` |

Le gérant se connecte avec son e-mail, l'adhérent avec son téléphone. Ce sont des personnes fictives. Changez ces mots de passe pour une vraie salle.

> Les dates de démonstration ont été calculées le 28 décembre 2026. Avec le temps, des abonnements expirent. Avant une présentation, regardez le badge des adhérents que vous allez montrer.

---

## 3. Les dossiers

Imaginez un restaurant : la **Vue** est la salle, le **Contrôleur** est le serveur, le **Service** est le cuisinier et la **base** est le garde-manger.

| Dossier | Rôle simple |
|---|---|
| `Controllers` | Reçoit le clic et choisit la réponse |
| `Services` | Applique les règles : prix, dates, accès |
| `Entities` | Une classe = une table de la base |
| `Data` | Le lien entre C# et SQL Server, et les données de départ |
| `Migrations` | L'histoire des changements de la base |
| `ViewModels` | Les données d'une page ou d'un formulaire, avec leurs contrôles |
| `Models` | Les listes de valeurs fixes : statuts, rôles, motifs de refus |
| `Views` | Les pages (Razor) |
| `wwwroot` | CSS, JavaScript, images, police |

---

## 4. Les fichiers importants

| Fichier | À quoi il sert |
|---|---|
| `Program.cs` | Démarre l'application et déclare les services |
| `appsettings.json` | Contient la chaîne de connexion `GymManagerConnection` |
| `Data/GymDbContext.cs` | Liste les tables et les relations |
| `Data/DbInitializer.cs` | Ajoute rôles, compte gérant, tarifs et horaires s'ils manquent |
| `Data/DonneesDemo.cs` | Ajoute les 30 adhérents fictifs |
| `Services/AccesService.cs` | Décide si l'entrée est autorisée |
| `Services/AbonnementService.cs` | Calcule la date de fin et le prix |
| `Services/PaiementService.cs` | Enregistre et annule les paiements |
| `Services/QrCodeService.cs` | Crée les QR Codes et protège leur code |
| `Services/ParametresService.cs` | Lit et modifie horaires, tarifs et contact |
| `Services/HeureMaroc.cs` | Convertit l'heure de la base en heure du Maroc |
| `Controllers/GerantController.cs` | Partie commune des contrôleurs du gérant |
| `Views/Shared/_LayoutPublic.cshtml` | Cadre des pages publiques |
| `Views/Shared/_LayoutGerant.cshtml` | Cadre de l'espace gérant |
| `Views/Shared/_LayoutAdherent.cshtml` | Cadre de l'espace adhérent |
| `wwwroot/js/app.js` | Ouvre les fenêtres et envoie les formulaires sans recharger la page |
| `wwwroot/js/scanner.js` | Lit le QR Code avec la caméra |

---

## 5. Le parcours d'une requête : un scan

Exemple : Youssef présente son QR Code un mardi à 18 h.

1. **La caméra.** `wwwroot/js/scanner.js` lit le code, par exemple `Z7-...`.
2. **L'envoi.** Le JavaScript envoie ce code en POST à `/Scanner/Controler`.
3. **La sécurité.** `[Authorize]` vérifie que c'est le gérant. `[ValidateAntiForgeryToken]` vérifie que la demande vient de notre site.
4. **Le contrôleur.** `ScannerController.Controler` ne décide rien. Il appelle `AccesService`.
5. **La recherche.** Le service transforme le code en empreinte et cherche la même dans la table `QrCodes`. Il trouve Youssef.
6. **La règle.** `ChercherMotifRefus` pose ses questions. Aucun refus : l'accès est autorisé.
7. **La base.** Une ligne est ajoutée dans la table `Acces`. Entity Framework Core écrit le SQL.
8. **La réponse.** Le contrôleur renvoie du JSON : autorisé, nom, abonnement. L'écran affiche « Accès autorisé ».

Le navigateur lit et affiche. **C'est toujours le serveur qui décide.**

---

## 6. Les tables et les relations

```text
 Utilisateur (compte de connexion)
      | 1
      | 0..1
  ADHERENT 1 ------ N ABONNEMENT N ------ 1 TYPEABONNEMENT
      |                    | 0..1                 | 1
      |                    | N                    | N
      | 1 ----------- N PAIEMENT        TYPEABONNEMENTACTIVITE
      |                                           | N
      | 1 -- N ACCES                              | 1
      | 1 -- N QRCODEPERSONNEL                ACTIVITE
      | 1 -- N TOKENACTIVATION

  PARAMETRESSALLE (une ligne)      HORAIREJOUR (une ligne par jour)
```

- **Relation 1-N.** Un adhérent a plusieurs abonnements. Un abonnement appartient à un seul adhérent.
- **Relation N-N.** Un type d'abonnement contient plusieurs activités, et une activité est dans plusieurs types. La table du milieu est `TypeAbonnementActivite`.
- **Relation 1 - 0..1.** Un adhérent peut avoir un compte, ou ne pas encore en avoir.
- **Paiement sans abonnement.** C'est le cas des frais d'inscription.

Identity ajoute ses tables pour les comptes et les rôles. ASP.NET Core ajoute `DataProtectionKeys` pour ses clés de chiffrement.

---

## 7. La règle d'accès

Le serveur pose les questions dans cet ordre. Au premier « non », il refuse.

| | Question | Motif du refus |
|---|---|---|
| 1 | Le QR Code est-il connu ? | QR Code inconnu |
| 2 | L'adhérent est-il actif ? | Adhérent désactivé |
| 3 | L'abonnement est-il en cours, non suspendu et payé ? | Aucun, expiré, suspendu ou paiement requis |
| 4 | Est-ce son jour ? | Journée réservée aux femmes ou aux hommes |
| 5 | La salle est-elle ouverte ? | Salle fermée |

Exemple : Youssef vient un lundi. Questions 1 à 3 : oui. Question 4 : non, le lundi est réservé aux femmes. Il est refusé.

- Lundi, mercredi, vendredi : femmes.
- Mardi, jeudi, samedi : hommes.
- Dimanche : fermé.

Le gérant peut changer ces horaires dans Paramètres. Chaque contrôle est enregistré, même refusé. Le **contrôle manuel** utilise la même règle, sans la question 1.

### Les deux QR Codes

| | QR d'activation | QR personnel |
|---|---|---|
| Sert à | créer le compte | entrer dans la salle |
| Durée | 48 heures, une seule fois | à chaque visite |
| Contient | un lien | un code au hasard, sans nom ni téléphone |

La base garde l'**empreinte** du code (SHA-256). Elle permet de comparer, pas de retrouver le code. Pour le QR personnel, elle garde aussi une copie **chiffrée**, pour pouvoir le réafficher.

---

## 8. Démonstration de 5 minutes

**Avant :** ouvrez une fenêtre normale pour le gérant et une fenêtre privée pour l'adhérent.

| Temps | Fenêtre | Ce que vous faites | Ce que vous dites |
|---|---|---|---|
| 0:00 | Adhérent | Page d'accueil, puis Horaires | « Les tarifs et les horaires viennent de la base. » |
| 0:30 | Gérant | Connexion, tableau de bord | « Le gérant voit les revenus, les expirés et les impayés. » |
| 1:00 | Gérant | Adhérents > Ajouter, avec un numéro neuf | « Le téléphone est unique. Le serveur le vérifie. » |
| 1:30 | Gérant | Fiche > Nouvel abonnement | « Le prix et la date de fin sont calculés par le serveur. » |
| 2:00 | Gérant | Enregistrer un paiement | « L'abonnement payé devient actif. » |
| 2:30 | Gérant | Scanner > Outils de démonstration, un **mardi** à 18 h, puis « Actif, homme » | « Accès autorisé. » |
| 2:50 | Gérant | Même personne, un **lundi** | « Refusé : journée réservée aux femmes. » |
| 3:10 | Gérant | « Expiré », puis « Impayé », un jour qui leur convient | « Chaque refus a sa raison. » |
| 3:40 | Gérant | Menu Accès | « Tous les contrôles sont gardés. » |
| 4:00 | Adhérent | Connexion avec `0612345678` | « L'adhérent voit seulement ses propres données. » |
| 4:30 | Adhérent | Tapez `/Dashboard` après l'adresse du site | « Accès refusé : ce n'est pas son rôle. » |

Les outils de démonstration permettent de choisir le jour. La présentation marche donc même un dimanche. Ces contrôles portent la mention « Simulation ».

**Pour montrer la caméra :** ouvrez le QR de Youssef sur votre téléphone (une photo suffit), puis cliquez sur « Démarrer la caméra ». Essayez avant la présentation. Si elle ne marche pas, tapez le code écrit sous le QR.

**Pour montrer l'activation :** Fiche > Créer le QR d'activation, puis ouvrez le lien dans la fenêtre privée. Le SMS est simulé : le code s'affiche à l'écran.

---

## 9. 15 questions du formateur

**1. Que veut dire MVC ?**
Modèle, Vue, Contrôleur. On sépare les données, les pages et la gestion des clics.

**2. Pourquoi un dossier Services ?**
Pour écrire chaque règle une seule fois. Le scan et le contrôle manuel utilisent la même.

**3. À quoi sert une interface comme `IAccesService` ?**
Elle dit ce qu'il faut faire, pas comment. On peut changer le code derrière sans toucher au contrôleur.

**4. Qu'est-ce que l'injection de dépendances ?**
Le contrôleur demande un service dans son constructeur et ASP.NET Core le lui donne. Les services sont déclarés dans `Program.cs`.

**5. Qu'est-ce qu'Entity Framework Core ?**
Un outil qui relie les classes C# aux tables SQL. On écrit du C#, il écrit le SQL.

**6. À quoi sert une migration ?**
À modifier la base sans la supprimer. Chaque migration est une étape.

**7. Où est la relation N-N ?**
Entre les types d'abonnement et les activités, avec la table `TypeAbonnementActivite`.

**8. Pourquoi des ViewModels ?**
Pour recevoir seulement les champs prévus. Personne ne peut envoyer un champ caché comme le statut.

**9. Comment protégez-vous les pages ?**
Avec `[Authorize(Roles = Roles.Gerant)]` ou `Roles.Adherent`. Sans le bon rôle, on voit « Accès refusé ».

**10. À quoi sert `[ValidateAntiForgeryToken]` ?**
À refuser un formulaire envoyé par un autre site. C'est la protection CSRF.

**11. Comment sont gardés les mots de passe ?**
Identity garde seulement leur hash. Personne ne peut les lire. Après 5 essais faux, le compte est bloqué quelques minutes.

**12. Pourquoi valider deux fois, navigateur et serveur ?**
Le navigateur aide l'utilisateur tout de suite. Le serveur protège, car on peut contourner le navigateur.

**13. Pourquoi une transaction pour le paiement ?**
On écrit le paiement et le statut de l'abonnement. Si l'un échoue, tout est annulé.

**14. Pourquoi ne jamais supprimer un adhérent ou un paiement ?**
Pour garder l'historique. L'adhérent est désactivé, le paiement est annulé avec un motif.

**15. Vous utilisez du JavaScript : est-ce du React ?**
Non. C'est du JavaScript simple. Les pages sont créées par le serveur avec Razor.

---

## 10. Tests, limites et choix

### Tests faits

| Parcours | Résultat |
|---|---|
| Connexion gérant et adhérent, mauvais mot de passe | Réussi |
| Ajouter et modifier un adhérent, téléphone en double | Réussi |
| Abonnement, paiement, annulation, suspension | Réussi |
| Scan autorisé | Réussi |
| Scans refusés : expiré, impayé, suspendu, mauvais jour, fermé, inconnu | Réussi |
| Contrôle manuel | Réussi |
| Activation d'un compte, lien déjà utilisé | Réussi |
| Un adhérent ouvre une page du gérant (T6) | Réussi : accès refusé |
| Comparaison avec le site d'origine, ordinateur et téléphone (375 px) | Même rendu, sauf les différences ci-dessous |

### Limites

- **La caméra réelle n'a pas été testée.** La lecture d'une image de QR Code l'a été.
- **L'impression n'a pas été testée** sur une vraie imprimante.
- **Les SMS sont simulés.** Un vrai envoi demande un fournisseur payant.
- « Mot de passe oublié » n'existe pas : ce n'est pas dans le cahier des charges.
- Sur un autre ordinateur, les QR personnels ne peuvent plus être réaffichés. Il faut en créer un nouveau depuis la fiche.

### Différences avec le site d'origine

- Le code sous le QR est plus long, pour être impossible à deviner.
- « Réinitialiser la démo » a disparu, car les données ne doivent jamais être effacées. À la place : la gestion des formules et des activités.

### Choix faits

- La date de fin et le prix sont calculés par le serveur. On ne les tape pas à la main.
- Le dernier jour de l'abonnement est inclus.
- Les anciens prix d'exemple ont été remplacés par ceux de ZONE 7 : 200 DH par mois, 600, 1 200 et 2 400 DH.
- Un adhérent créé avant ZONE 7 n'a pas « femme » ou « homme » dans sa fiche. Il faut le compléter, sinon l'entrée est refusée.
- Les dates sont gardées en heure universelle dans la base et affichées à l'heure du Maroc.

Les photos et les bibliothèques sont citées dans [CREDITS.md](CREDITS.md).
