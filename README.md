# DeliveryFlowManager - Projet Qualité Logiciel

## Groupe MIAGE
**Membres du groupe :**
* **Nassim Bellarab**
* **Chakib Cheikhi**
* **Salmane El Khatib**

---

Ce projet a été réalisé dans le cadre du module **Qualité Logiciel**. Il s'agit d'une application professionnelle de gestion et de suivi des flux de livraison (Windows Forms en C# .NET 8) conçue pour démontrer la maîtrise des concepts avancés de la programmation orientée objet (POO) et de la qualité du code en C#.

L'application permet de gérer trois types de livraisons (internes, partenaires et retours clients), d'affecter des coursiers, de suivre les transitions d'états de manière sécurisée et d'afficher des statistiques en temps réel via un tableau de bord et un tableau de suivi.

---

## Intégration des 5 Concepts Clés du Cours

Pour répondre aux exigences élevées de qualité et de structure pour un groupe de 3 personnes, ce projet met en œuvre de manière approfondie les 5 notions clés du cours :

### 1. Les Énumérations (`Enums`)
Les énumérations sont utilisées pour typer fortement les données et interdire les états invalides, ce qui garantit la robustesse de l'application.
* **Fichiers concernés** :
  * `Domain/Enums/DeliveryStatus.cs` : Gère les états du cycle de vie d'une livraison (`Created`, `Assigned`, `Prepared`, `InTransit`, `Delivered`, `ReturnRequested`, `Returned`, `Inspected`, `RefundApproved`, `Closed`).
  * `Domain/Enums/PriorityLevel.cs` : Définit les niveaux de priorité (`Low`, `Medium`, `High`, `Critical`).
  * `Domain/Enums/CourierType.cs` : Définit les types de coursiers (`Internal`, `Partner`).
  * `Domain/Enums/DeliveryType.cs` : Définit les types de flux (`Internal`, `Partner`, `Return`).

### 2. Les Méthodes d'Extension (`Extension Methods`)
Les méthodes d'extension permettent d'ajouter des comportements aux types existants (y compris aux énumérations et aux classes système) sans modifier leur code source ni utiliser d'héritage, ce qui rend le code plus fluide et plus lisible.
* **Fichiers concernés** :
  * `Shared/Extensions/DeliveryStatusExtensions.cs` : Ajoute `.ToFriendlyName()` pour obtenir un libellé propre en français et `.ToBadgeColor()` pour associer automatiquement une couleur graphique Windows Forms à chaque statut.
  * `Shared/Extensions/CourierTypeExtensions.cs` : Ajoute `.ToLabel()` pour formater le type de coursier.
  * `Shared/Extensions/DeliveryTypeExtensions.cs` : Ajoute `.ToLabel()` pour formater le type de livraison.
  * `Shared/Extensions/DateTimeExtensions.cs` : Ajoute `.ToFriendlyString()` pour un affichage élégant des dates.

### 3. Les Classes Partielles (`Partial Classes`)
Les classes partielles sont utilisées pour séparer proprement le code généré automatiquement par le concepteur d'interface graphique Windows Forms du code de logique métier et événementielle écrit par les développeurs. Cela facilite la maintenance et évite d'altérer accidentellement le design visuel.
* **Fichiers concernés** :
  * `Presentation/Forms/MainForm.cs` et `Presentation/Forms/MainForm.Designer.cs`
  * `Presentation/Forms/DeliveryForm.cs` et `Presentation/Forms/DeliveryForm.Designer.cs`
  * `Presentation/Forms/StatusBoardForm.cs` et `Presentation/Forms/StatusBoardForm.Designer.cs`
  * `Presentation/Forms/CourierForm.cs` et `Presentation/Forms/CourierForm.Designer.cs`

### 4. L'Héritage (`Inheritance`)
L'héritage est modélisé de manière rigoureuse pour réutiliser le code commun tout en permettant des spécialisations strictes pour chaque type de flux de livraison.
* **Classe de base (Abstraite)** :
  * `Domain/Abstracts/DeliveryOrderBase.cs` : Contient les propriétés communes (Référence, Nom du client, Adresse, Statut, Priorité, Historique des actions) et la logique commune de transition d'état et de journalisation.
* **Classes dérivées (Spécialisées)** :
  * `Domain/Entities/InternalDelivery.cs` : Spécialisation pour les livraisons internes avec affectation d'un coursier interne spécifique.
  * `Domain/Entities/PartnerDelivery.cs` : Spécialisation pour les livraisons confiées à un transporteur partenaire, incluant le suivi du nom du partenaire et du numéro de suivi externe.
  * `Domain/Entities/CustomerReturn.cs` : Spécialisation pour les retours de marchandises, incluant le motif du retour (`ReturnReason`), l'état d'inspection et le remboursement.

### 5. Le Polymorphisme (`Polymorphism`)
Le polymorphisme permet de traiter de manière uniforme des objets de types différents héritant de la même classe de base. L'application manipule une liste générique de `DeliveryOrderBase` sans se soucier du type concret, tandis que le comportement approprié est exécuté dynamiquement au moment de l'exécution.
* **Polymorphisme par redéfinition (méthodes abstraites/virtuelles)** :
  * `GetSummary()` (Méthode Abstraite) : Redéfinie dans `InternalDelivery`, `PartnerDelivery` et `CustomerReturn` pour fournir un résumé personnalisé et dynamique propre à chaque type de livraison.
  * `GetWorkflowLabel()` (Méthode Abstraite) : Fournit le nom du processus spécifique à afficher dans les en-têtes de formulaires.
  * `GetValidTransitions()` (Méthode Abstraite) : Chaque type de livraison définit son propre automate d'états (le cycle de vie d'un retour client est très différent de celui d'une livraison partenaire !).
  * `CanTransitionTo()` (Méthode Virtuelle) : Permet de valider si un changement de statut est autorisé selon les règles métier définies par la sous-classe.

---

## Fonctionnalités Principales de l'Application

1. **Tableau de Bord Principal (`MainForm`)** :
   * Visualisation globale de toutes les livraisons dans un tableau dynamique (`DataGridView`).
   * Boutons dédiés pour créer chaque type de livraison (Interne, Partenaire, Retour) ouvrant des formulaires adaptés.
   * Double-clic sur une ligne pour ouvrir le détail et modifier le statut de la livraison sélectionnée.
   * Sauvegarde et chargement automatique dans un fichier JSON (`deliveries.json` situé dans vos Documents) pour la persistance des données.

2. **Tableau de Suivi en Temps Réel (`StatusBoardForm`)** :
   * Un écran séparé qui affiche les livraisons actives et leurs dernières mises à jour.
   * Il implémente un mécanisme de notification en temps réel pour mettre à jour l'affichage dès qu'une modification survient sur le tableau principal.

3. **Gestion des Coursiers (`CourierForm`)** :
   * Une interface complète pour lister, ajouter et gérer la disponibilité des coursiers internes et partenaires.

4. **Tableau de Bord Statistique (`DashboardForm`)** :
   * Affiche des compteurs dynamiques par statut (Total, Créé, Affecté, En transit, Livré, Fermé).

5. **Historique des Actions (`HistoryForm`)** :
   * Affiche la traçabilité complète de chaque livraison (chaque changement d'état, affectation ou note est enregistré avec la date, l'auteur et les détails).

---

## Architecture et Qualité du Code

Le projet suit les principes de la **Clean Architecture** avec un découpage clair en couches :
* **Domain** : Contient les entités, les enums et les objets de valeur (aucune dépendance externe).
* **Application** : Contient les interfaces, les fabriques (`DeliveryFactory`) et les services de flux de travail.
* **Infrastructure** : Gère la persistance des données (écriture/lecture asynchrone sécurisée en JSON avec sérialisation moderne optimisée).
* **Presentation** : L'interface utilisateur Windows Forms.
* **Shared** : Contient les helpers de validation et les méthodes d'extension.

Ce découpage garantit une excellente **séparation des préoccupations** (Separation of Concerns), facilitant grandement la testabilité et l'évolution de l'application.
