# Guide de GymManager

Projet de fin de module .NET - Hiba Elmaryghy, EMSI, 4IIR - Formateur : Said Wahid

GymManager remplace le cahier papier d'une petite salle de sport. Le gérant gère les adhérents, les abonnements, les paiements et l'entrée. L'adhérent a un petit espace sur son téléphone.

## Sommaire

1. [Lancer le projet](#1-lancer-le-projet)
2. [L'architecture MVC](#2-larchitecture-mvc)
3. [Les fichiers importants](#3-les-fichiers-importants)
4. [Le parcours d'une requête](#4-le-parcours-dune-requête)
5. [Les tables et les relations](#5-les-tables-et-les-relations)
6. [La règle RG09 et les QR Codes](#6-la-règle-rg09-et-les-qr-codes)
7. [Démonstration de 5 minutes](#7-démonstration-de-5-minutes)
8. [15 questions du formateur](#8-15-questions-du-formateur)
9. [Ce qui est fait, ce qui ne l'est pas](#9-ce-qui-est-fait-ce-qui-ne-lest-pas)

---

## 1. Lancer le projet

### Avec Visual Studio

1. Ouvrez `ElmaryghyHiba_Solution.slnx`.
2. En haut, à côté du bouton vert, choisissez un profil :
   - **https** : lance l'application avec vos données.
   - **demo** : fait la même chose et ajoute 6 adhérents fictifs. C'est le profil conseillé pour la présentation.
3. Appuyez sur **F5**.

### Avec un terminal

Placez-vous dans le dossier `ElmaryghyHiba_MVC`, puis tapez l'une des deux commandes :

```powershell
dotnet run --launch-profile https
```

```powershell
dotnet run --launch-profile demo
```

L'adresse est `https://localhost:7223`.

### Et les migrations ?

Vous n'avez rien à faire. Au démarrage, l'application applique elle-même les migrations manquantes, sans effacer vos données.

Pour montrer la commande au formateur, dans la Console du Gestionnaire de package :

```powershell
Update-Database
```

### Comptes de test

| Qui | Identifiant | Mot de passe | Disponible |
|---|---|---|---|
| Gérant | `gerant@gymmanager.ma` | `Gerant2026` | toujours |
| Yassine (accès autorisé) | `0600000001` | `Demo2026` | profil demo |
| Salma (abonnement expiré) | `0600000002` | `Demo2026` | profil demo |
| Omar (paiement requis) | `0600000003` | `Demo2026` | profil demo |

Le profil demo ajoute aussi trois adhérents sans compte : Nadia (expire bientôt), Karim (suspendu) et Imane (désactivée).

> Les adhérents de démo sont ajoutés dans votre base et y restent. Leurs dates sont calculées le jour de l'ajout. Lancez donc le profil demo pour la première fois **le jour de la présentation ou la veille**.

Ces mots de passe servent seulement aux tests. Il faut les changer pour une vraie salle.

---

## 2. L'architecture MVC

Imaginez un restaurant :

- la **Vue** est la salle : ce que le client voit ;
- le **Contrôleur** est le serveur : il prend la commande et rapporte le plat ;
- le **Service** est le cuisinier : il connaît les recettes, donc les règles ;
- la **base de données** est le garde-manger.

| Dossier | Rôle simple |
|---|---|
| `Controllers` | Reçoit le clic et choisit la page à afficher |
| `Services` | Applique les règles de gestion (RG01 à RG15) |
| `Entities` | Une classe = une table de la base |
| `Data` | Le lien entre le code C# et SQL Server |
| `Migrations` | L'histoire des changements de la base |
| `ViewModels` | Les données d'un formulaire, avec leurs contrôles de saisie |
| `Models` | Les listes de valeurs fixes (statuts, rôles, motifs) |
| `Views` | Les pages affichées (Razor + Bootstrap) |
| `wwwroot` | Les fichiers CSS et JavaScript |

---

## 3. Les fichiers importants

### Démarrage et données

- **`Program.cs`** : le point de départ. Il déclare les services, règle la connexion des utilisateurs et démarre le site.
- **`Data/GymDbContext.cs`** : la liste des tables et leurs relations. C'est ici qu'on dit que le téléphone est unique.
- **`Data/DbInitializer.cs`** : applique les migrations, puis ajoute les 4 types, les 3 activités, les rôles et le compte gérant s'ils manquent.
- **`Data/DonneesDemo.cs`** : les 6 adhérents fictifs du profil demo.

### Entités

- **`Entities/Abonnement.cs`** : la table des abonnements. Elle contient aussi de petites méthodes : est-il expiré ? est-il payé aujourd'hui ?
- **`Entities/Paiement.cs`** : la table des paiements. La méthode `Couvre` dit si un jour est payé.
- **`Entities/Utilisateur.cs`** : le compte de connexion. Un adhérent n'en a un qu'après l'activation.

### Services

- **`Services/AdherentService.cs`** : ajoute, modifie, recherche et désactive. Si le téléphone change, le compte de connexion change aussi.
- **`Services/CatalogueService.cs`** : gère les types d'abonnement et les activités, avec leur lien N-N.
- **`Services/AbonnementService.cs`** : propose la date de fin et le prix, et refuse deux abonnements sur la même période.
- **`Services/PaiementService.cs`** : enregistre ou annule un paiement et met à jour l'abonnement. Il trouve aussi les impayés et crée le fichier CSV.
- **`Services/AccesService.cs`** : le cœur du projet. Il applique la règle RG09 et enregistre chaque contrôle.
- **`Services/QrCodeService.cs`** : crée les jetons secrets et dessine les QR Codes.
- **`Services/ActivationService.cs`** : crée le lien de 48 heures, puis le compte du client.
- **`Services/IOtpService.cs`** et **`OtpSimuleService.cs`** : le code à 6 chiffres. La version actuelle l'affiche à l'écran au lieu d'envoyer un SMS.
- **`Services/HeureMaroc.cs`** : la base garde l'heure universelle (UTC), et ce fichier la convertit à l'heure du Maroc.

### Contrôleurs

- **`AccountController`** : connexion, déconnexion et page « Accès interdit ».
- **`AdherentsController`, `AbonnementsController`, `PaiementsController`, `TypesAbonnementController`, `ActivitesController`** : les pages de gestion, réservées au gérant.
- **`AccesController`** : scan, contrôle manuel et historique.
- **`DashboardController`** : le tableau de bord.
- **`ActivationController`** : les 3 étapes d'activation du compte.
- **`EspaceClientController`** : l'espace de l'adhérent, en lecture seule.

### JavaScript

- **`wwwroot/js/scan.js`** : ouvre la caméra et envoie le jeton au serveur.
- **`wwwroot/js/abonnement.js`** : remplit la date de fin et le prix quand on choisit un type.
- **`wwwroot/js/dashboard.js`** : dessine les 3 graphiques.

---

## 4. Le parcours d'une requête

Exemple : Omar paie 250 DH.

1. **Le clic.** Le gérant remplit le formulaire et clique sur « Enregistrer le paiement ». Page : `Views/Paiements/Create.cshtml`.
2. **Le contrôle dans le navigateur.** Si le montant est vide, un message rouge s'affiche tout de suite.
3. **L'arrivée au contrôleur.** `PaiementsController.Create` reçoit les données. `[Authorize]` vérifie que c'est le gérant. `[ValidateAntiForgeryToken]` vérifie que le formulaire vient bien de notre site.
4. **Le deuxième contrôle.** Le serveur vérifie encore les données avec `ModelState.IsValid`, car on ne fait jamais confiance au navigateur.
5. **Les règles.** `PaiementService.EnregistrerAsync` vérifie que la période payée est dans les dates de l'abonnement.
6. **L'enregistrement.** Le service ajoute le paiement et passe l'abonnement à « Actif ». Les deux sont dans une **transaction** : tout est enregistré, ou rien.
7. **La base.** Entity Framework Core transforme le C# en commande SQL `INSERT` et `UPDATE`.
8. **Le retour.** Le contrôleur renvoie vers la fiche d'Omar, avec un message vert.

---

## 5. Les tables et les relations

```text
 Utilisateur (compte de connexion)
      | 1
      | 0..1
  ADHERENT 1 ------ N ABONNEMENT N ------ 1 TYPEABONNEMENT
      |                    | 1                    | 1
      |                    | N                    | N
      | 1 ----------- N PAIEMENT        TYPEABONNEMENTACTIVITE
      |                                           | N
      | 1 -- N ACCES                              | 1
      | 1 -- N QRCODEPERSONNEL                ACTIVITE
      | 1 -- N TOKENACTIVATION
```

Le projet a 9 tables métier, plus la table des utilisateurs, ce qui fait les 10 tables du cahier des charges. Identity ajoute ses propres tables pour les rôles.

**Relation 1-N.** Un adhérent peut avoir plusieurs abonnements, mais un abonnement appartient à un seul adhérent.

**Relation N-N.** Le type Annuel inclut Musculation et Cardio. Et Cardio est aussi dans Trimestriel. Il faut donc une table au milieu, `TypeAbonnementActivite`, avec une ligne par lien.

---

## 6. La règle RG09 et les QR Codes

### Les 5 questions du serveur

Le serveur pose les questions dans l'ordre. Au premier « non », il refuse.

| | Question | Si la réponse est non |
|---|---|---|
| 1 | Le QR est-il connu et non révoqué ? | QR inconnu ou révoqué |
| 2 | L'adhérent est-il actif ? | Adhérent désactivé |
| 3 | A-t-il un abonnement pour aujourd'hui ? | Aucun abonnement, ou Abonnement expiré |
| 4 | L'abonnement est-il non suspendu ? | Abonnement suspendu |
| 5 | Est-il Actif et le jour est-il payé ? | Paiement requis |

Cinq « oui » : l'écran devient vert, **Accès autorisé**. Dans tous les cas, le contrôle est enregistré.

Exemple : l'abonnement d'Omar va du 1er au 31. Il n'a pas payé. Questions 1 à 4 : oui. Question 5 : non. Résultat : « Paiement requis ».

Le **contrôle manuel** pose les questions 2 à 5. Il n'y a pas de QR à vérifier, car le gérant a reconnu la personne.

### Les deux QR Codes

| | QR d'activation | QR personnel |
|---|---|---|
| Sert à | créer le compte | entrer dans la salle |
| Utilisation | une seule fois, 48 heures | à chaque visite |
| Contient | un lien avec un jeton | un jeton seul |

### Comment le jeton est protégé

Le jeton est un long texte tiré au hasard. Il ne contient ni nom, ni téléphone.

1. La base garde son **empreinte** (hash SHA-256). C'est comme une empreinte de doigt : on peut comparer, mais pas retrouver la personne.
2. Au scan, le serveur calcule l'empreinte du jeton lu et cherche la même dans la base.
3. Pour le QR personnel, la base garde aussi une copie **chiffrée**. Sans elle, le client ne pourrait pas réafficher son QR à chaque visite. Seul le serveur peut la lire.

---

## 7. Démonstration de 5 minutes

**Avant de commencer :** lancez le profil **demo**. Ouvrez une fenêtre normale pour le gérant, et une fenêtre de navigation privée pour le client.

| Temps | Fenêtre | Ce que vous faites | Ce que vous dites |
|---|---|---|---|
| 0:00 | Gérant | Connectez-vous et montrez le tableau de bord | « Le gérant voit tout de suite les expirés et les impayés. » |
| 0:40 | Gérant | Adhérents > Ajouter un adhérent, avec un numéro neuf comme `0611223344` | « Seul le gérant crée un adhérent. Un QR d'activation est créé. » |
| 1:10 | Client | Copiez le lien affiché sous le QR et ouvrez-le | « Normalement, le client scanne ce QR avec son téléphone. » |
| 1:20 | Client | Saisissez le téléphone, le code affiché, puis un mot de passe | « Le SMS est simulé. Le code dure 5 minutes, avec 3 essais. » |
| 2:00 | Client | Connectez-vous et ouvrez « Mon QR Code ». Copiez le jeton | « Ce QR ne contient aucune donnée personnelle. » |
| 2:20 | Gérant | Fiche > Nouvel abonnement > Mensuel > Enregistrer | « La date de fin et le prix sont proposés. Statut : en attente. » |
| 2:50 | Gérant | Scanner > collez le jeton > Contrôler | « Refusé en rouge : paiement requis. » |
| 3:10 | Gérant | Voir la fiche > Payer > Enregistrer le paiement | « L'abonnement devient Actif. » |
| 3:40 | Gérant | Scanner > collez le même jeton | « Autorisé en vert. » |
| 4:00 | Gérant | Fiche de Salma > Contrôle manuel | « Client sans téléphone : même règle. Abonnement expiré. » |
| 4:20 | Gérant | Menu Accès | « Chaque contrôle est gardé, même les refus. » |
| 4:40 | Client | Tapez `/Dashboard` à la fin de l'adresse du site | « Accès interdit : le rôle Adhérent n'a pas le droit. » |

**Pour utiliser la caméra :** cliquez sur « Démarrer la caméra », acceptez, puis montrez le QR. Vous pouvez le photographier avec votre téléphone avant la présentation. Essayez-le une fois avant demain. Si la caméra ne marche pas, collez le jeton.

**Scanner le QR d'activation avec un vrai téléphone (facultatif) :** `localhost` désigne l'appareil lui-même, donc le téléphone ne trouve pas votre ordinateur. Pour y arriver :

1. mettez les deux appareils sur le même Wi-Fi ;
2. trouvez l'adresse IPv4 de l'ordinateur avec `ipconfig`, par exemple `192.168.1.20` ;
3. dans `appsettings.json`, mettez `"UrlPublique": "http://192.168.1.20:5133"` ;
4. lancez `dotnet run --launch-profile http --urls http://0.0.0.0:5133` et acceptez le message du pare-feu.

Je n'ai pas testé cette partie sur un vrai téléphone. Pour la présentation, le lien copié est plus sûr.

---

## 8. 15 questions du formateur

**1. Que veut dire MVC ?**
Modèle, Vue, Contrôleur. On sépare les données, les pages et la gestion des clics.

**2. Pourquoi un dossier Services ?**
Pour mettre les règles à un seul endroit. Le scan et le contrôle manuel utilisent ainsi la même règle RG09.

**3. À quoi sert une interface comme `IOtpService` ?**
Elle dit ce qu'il faut faire, pas comment. On peut remplacer le SMS simulé par un vrai SMS sans changer le reste.

**4. Qu'est-ce que l'injection de dépendances ?**
Le contrôleur demande un service dans son constructeur et ASP.NET Core le lui donne. Les services sont déclarés dans `Program.cs`.

**5. Qu'est-ce qu'Entity Framework Core ?**
Un outil qui relie les classes C# aux tables SQL. On écrit du C#, il écrit le SQL.

**6. À quoi sert une migration ?**
À modifier la base sans la supprimer. Chaque migration est une étape de son histoire.

**7. Où est la relation N-N ?**
Entre les types d'abonnement et les activités. La table `TypeAbonnementActivite` a une clé composée de deux colonnes.

**8. Pourquoi des ViewModels et pas directement les entités ?**
Pour ne recevoir que les champs autorisés. Un formulaire ne peut pas changer un champ caché comme le statut.

**9. Comment protégez-vous les pages ?**
Avec `[Authorize(Roles = Roles.Gerant)]` sur les contrôleurs. Un adhérent voit « Accès interdit ».

**10. À quoi sert `[ValidateAntiForgeryToken]` ?**
À refuser un formulaire envoyé par un autre site à la place de l'utilisateur. C'est la protection CSRF.

**11. Comment sont gardés les mots de passe ?**
Identity garde seulement leur hash. Personne ne peut lire le mot de passe dans la base.

**12. Pourquoi une transaction pour le paiement ?**
Il y a deux écritures : le paiement et le statut. Si la deuxième échoue, la première est annulée.

**13. Pourquoi ne jamais supprimer un adhérent ou un paiement ?**
Pour garder l'historique. L'adhérent est désactivé et le paiement est annulé.

**14. Que se passe-t-il si quelqu'un copie le QR d'un adhérent ?**
Le gérant voit le nom à l'écran et peut vérifier la personne. Il peut révoquer le QR et en créer un nouveau.

**15. Comment un abonnement devient-il expiré ?**
Le serveur compare la date de fin à la date du jour à chaque affichage. Il n'y a donc rien à mettre à jour la nuit. Dans la base, la colonne Statut peut encore contenir « Actif », mais l'application affiche et applique « Expiré ».

---

## 9. Ce qui est fait, ce qui ne l'est pas

### Fait

- Toutes les fonctionnalités obligatoires : EG01 à EG17 et EC01 à EC07.
- Les trois facultatives : graphiques (EG18), révocation du QR (EG19) et export CSV (EG20).

### Tests du cahier des charges

Ils ont été passés sur une base de test séparée, avec un programme qui envoie de vraies requêtes à l'application.

| Test | Résultat |
|---|---|
| T1 - QR valide, abonnement payé | Réussi : accès autorisé et enregistré |
| T2 - Abonnement expiré | Réussi : refusé, « Abonnement expiré » |
| T3 - Jour non payé | Réussi : refusé, « Paiement requis » |
| T4 - QR d'activation déjà utilisé ou expiré | Réussi : activation refusée |
| T5 - Trois codes OTP faux | Réussi : bloqué, nouveau code nécessaire |
| T6 - Un adhérent ouvre une page du gérant | Réussi : accès interdit |
| T7 - Contrôle manuel | Réussi : même résultat, mention « Contrôle manuel » |
| T8 - Paiement sur un abonnement en attente | Réussi : il passe à Actif |

Pour T1 à T3, le jeton a été envoyé au serveur sans passer par la caméra. La lecture d'une image de QR par html5-qrcode a été vérifiée à part. **La caméra réelle reste à essayer sur votre ordinateur.**

### Pas fait

- **Vrais SMS** : il faut un fournisseur payant. Le cahier des charges accepte un OTP simulé (hypothèse H1).
- **Mot de passe oublié** : ce n'est pas demandé dans le cahier des charges.
- **Rappels, reçus PDF, assistant IA** : ce sont des évolutions futures (section 19).

### Choix faits quand le cahier ne précisait pas

- Le dernier jour est inclus. Un mois à partir du 1er mars se termine le 31 mars.
- « Paiements en attente » sur le tableau de bord compte les impayés de la règle RG08. Un abonnement qui commence plus tard n'est pas encore un impayé.
- Deux paiements validés ne peuvent pas couvrir le même jour du même abonnement.
- Un abonnement suspendu bloque sa période. Pour en créer un autre, modifiez d'abord ses dates.
- Un adhérent désactivé ne peut plus se connecter.
- Le gérant ne voit pas le QR personnel du client, comme l'indique le tableau des droits (section 5.3).
- Les prix de départ (250, 650, 1200 et 2200 DH) sont des exemples. Ils se changent dans le menu Types.
- Si la base est copiée sur un autre ordinateur, les QR personnels ne s'affichent plus chez les clients. Il suffit de cliquer sur « Régénérer le QR » dans la fiche.
