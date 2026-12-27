# Source — retour de Joris vers Tiama, 27 décembre 2026

Correction de contenu à partir de main `6b23b216`, avec les correctifs Source déjà installés. Publication installée : `1.0.0+6b23b216.source-joris-return`. Le moteur de règlement des combats possède déjà `winMap`/`winCell` ; aucune modification du moteur n'est nécessaire.

## Comportement

Les combats lancés par Joris après **La fureur de la protectrice (2568 / 19697)** et **Un vent de liberté (2569 / 19705)** renvoient désormais les vainqueurs sur **243139843**, case **262**, libre et marchable, adjacente au placement 263 de Tiama. Les lignes concernées sont 8035/243013126/94414 et 8035/243014150/83637. Les autres combats conservent leurs destinations.

Le règlement crédite le combat sur sa carte d'origine avant de préparer le retour. Le joueur doit encore parler à Tiama ; la quête n'est pas achevée par ce changement. Une défaite n'utilise pas la destination de victoire. La mort de l'allié Joris ne transforme pas, à elle seule, une victoire du personnage en défaite.

## Vérification

Huit scénarios de règlement sur une copie de la base 3.8.2.5 : pour chacune des deux quêtes, victoire/défaite avec Joris vivant/mort. Contrôles de l'événement de carte natif, de la position sauvegardée, du crédit sauvegardé de l'objectif et de la remise du journal à l'arrivée sans duplication, de la quête encore active, de la réponse de Tiama disponible et de la possibilité de retenter après défaite.

**586 tests distincts réussis, aucun échec ni test ignoré dans la campagne finale** : 118 ciblés/régressions (dont huit nouveaux cas de retour et cinq régressions du règlement des positions), 236 généraux, 25 connexion, 48 protocole Game et 159 serveur. Le premier essai du test attendait une notification de quête avant le retour, alors que le service la diffère jusqu'à l'arrivée pour ce règlement isolé ; le test final vérifie la remise différée sans duplication. Cette première campagne n'est pas ajoutée au total.

Publication Release win-x64 `1.0.0+6b23b216.source-joris-return`. Contrôles obligatoires du projet exécutés explicitement en Release avec les filtres 3.8, puis publication sans les répéter en Debug. Exécutable et seul fichier de contenu des combats installés, avec archive de retour arrière. Les avertissements de compilation préexistants, notamment NU1902 pour System.Net.Http.WinHttpHandler 10.0.0, restent hors de ce lot.

Arrêt propre effectué hors combat. **42 empreintes** de bases/configurations/profil/client identiques avant/après copie ; journal, position, XP/kamas et pensées d'Elil de ValidationBella identiques avant/après installation au contrôle. **21 fichiers de travaux locaux étrangers à la Source inchangés** et exclus de la compilation. Le client reste sur D:. Aucun journal réel de quête réinitialisé ; aucun push effectué.

## Préservation et rejeu

Les tests créent uniquement des personnages dans la copie isolée. L'installation remplace l'exécutable et `content/fights/npc_fights.json` ; aucune base, quête ou pensée d'Elil du joueur ne doit être remplacée. Le contrôle initial de la demande de pensée confirme l'objet **35021 ×1** à **11:41:08** et une unité en base. Les acquisitions ultérieures restent celles de la session en cours.

Après publication, sur un personnage ayant 19697 ou 19705 à faire : vaincre Zuhul, vérifier l'arrivée à côté de Tiama sans commande admin, puis poursuivre son dialogue. La validation graphique native de ce nouveau retour reste ouverte jusqu'à ce rejeu ; les parcours du 24 décembre restent des observations sur l'ancienne publication. La quête actuelle du joueur ne sera pas reculée pour préparer un test.

## Progression du joueur conservée

À la fin de la compilation, les six pensées **35021–35026 ×1 chacune** sont présentes ; la quête 2569 reste active à 3254 avec **19699, 19700 et 19701** sauvegardés. La première remise 35021 à 11:41:08 est une observation antérieure, pas le total final. Les mêmes objets/UID, journal et position sont retrouvés après installation. Ces contrôles ne qualifient pas les animations des six piliers ou tout le combat de la Vagabonde. Les preuves détaillées restent locales.

## Déconnexion et blocage du client pendant la publication

Le serveur a été arrêté à **12:04:38.495** pour installer cette Release, après la fin du combat 1005 à 12:04:34.171. Cette maintenance a interrompu la session du joueur. À **12:04:39.610**, le client a journalisé `Value cannot be null (e)` dans `InternalBigNotificationUI.RemoveNotifFromContainer`, après destruction de son interface. Le même processus Dofus était encore présent ; l'écran Jouer ne permettait pas de reprendre et Windows a ensuite affiché « Ne répond pas ». Aucun événement de crash Windows correspondant n'a été retrouvé lors du contrôle. La proximité des événements établit la déconnexion de maintenance ; elle ne prouve pas que cette seule exception explique tout le blocage.

La fermeture normale n'aboutissant pas, seul le processus Dofus figé a été arrêté, puis le client **sur D:** a été relancé par le launcher avec le compte déjà mémorisé. **ValidationBella reconnectée à 12:13:17**, carte **245895428**, case **272**, devant le cœur du golem émeraude. Le suivi de quête s'ouvre/se referme normalement et a été laissé visible. Au contrôle en lecture seule après reconnexion : journal, position, XP/kamas et **six pensées 35021–35026 ×1** identiques au contrôle d'installation. Le serveur n'a pas été redémarré une seconde fois.

Il s'agit d'une récupération de session vérifiée, pas d'un correctif permanent de l'exception de notification : aucun mod client n'a été modifié. La reconnexion après coupure serveur reste un scénario à reproduire de façon isolée avant de la déclarer corrigée.

Les fichiers temporaires de compilation isolée ont été supprimés après contrôle des empreintes publiées : **1 611 822 265 octets** retirés ; archives de tests, correctifs et retour arrière conservées. Les preuves détaillées restent locales.
