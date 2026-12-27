# Source 3.8.2.5 — La fureur de la protectrice, 23 décembre 2026

Ce lot prolonge la validation de 2552 vers la quête 2568. Base de compilation : main `6b23b216`, publication locale `1.0.0+6b23b216.source-fury`. Les travaux locaux étrangers à la Source sont exclus de la compilation. Les journaux, bases et profils ne sont pas versionnés.

## Défauts corrigés

L'accès aventure à l'Arène Vitrifiée était proposé avant le chaudron. Une victoire dans cet ordre pouvait laisser 19692 incomplet et empêcher de prendre le cœur. Les deux réponses d'entrée et les deux réponses de reprise exigent désormais 19691 acquis ; une quête 2568 terminée conserve la reprise.

Les scènes natives sont reliées aux seules actions acceptées : cœur 542980 / scène 1 sur 245631236 ; rune 542981 / scène 201 sur 243140865. Leur état final est restauré depuis le journal, y compris après quête terminée. Aucun nouveau cœur ni consommation ne découle d'une restauration.

La dernière réponse de Guira retire son acteur au moyen d'une marque personnelle et d'un retrait explicite. Sa condition de présence cesse à 19695. Aucune scène de disparition n'est inventée pour cette carte.

Le dernier objectif 19698 est associé à 94486, conformément à l'achèvement rédigé dans le dialogue de Tiama, et joue la scène 40 de la statue Pourpre. La statue reste éclairée après retour. Une ouverture à 71517 permet d'accepter 2569 même après fermeture de la conversation.

Les trois scènes et leurs cibles sont présentes dans les données du client installé 3.8.2.5. Le chaudron n'y contient pas de séquence native : son rendu n'est pas annoncé comme corrigé. Le parcours de référence est confronté au [guide de la quête](https://www.dofuspourlesnoobs.com/la-fureur-de-la-protectrice.html).

## Résultats techniques

**573 tests distincts réussis, aucun échec ni test ignoré dans la campagne finale** : 105 ciblés/régressions Source (dont neuf nouveaux cas de 2568 et 28 cas de portes/reprises), 236 généraux, 25 connexion, 48 protocole Game et 159 serveur. Les premières exécutions ayant révélé les défauts sont conservées séparément et ne s'ajoutent pas au total. Le test de reprise aventure exerce désormais le refus avec un journal vide puis la reprise avec le prérequis accompli.

Contrôles obligatoires exécutés explicitement en Release avec les filtres 3.8 ; publication finale sans répétition des campagnes en Debug. Cinq fichiers installés : exécutable et quatre fichiers de contenu ; 42 empreintes de bases, configurations, profil et client identiques avant/après copie. Le client reste sur D:. Aucun journal réel de quête n'est réinitialisé.

La compilation conserve les avertissements préexistants, notamment NU1902 pour System.Net.Http.WinHttpHandler 10.0.0 ; leur traitement est hors de ce lot.

## Observations natives et limites

Les traces du 22 corroborent le départ de 2568 à 22:27:25, 19689 à 22:27:33, 19690 à 22:28:00 et 19691 à 23:10:31 avec six chairs retirées. Avant le rejeu du 23, la sauvegarde attendait 19692 devant l'arène. Le cœur refusé à 22:46 précédait le chaudron ; il n'établit pas une victoire après prérequis.

Aucune progression n'est forcée pour installer ce lot. Les animations du cœur, du barrage et de la statue, la disparition visible de Guira, le premier Zuhul, les récompenses finales de quête et les reprises natives restent à rejouer ; l'arène et le cœur sont couverts ci-dessous. Un test de messages serveur ne valide pas leur rendu dans Unity. Le suivi détaillé figure dans [a_valider.md](../../a_valider.md).

Publication locale installée et démarrée : fenêtre serveur 3.8.2.5, protocole API 3.8.2.5 et services prêts. Journal de quête/position conservés ; fichiers temporaires de compilation supprimés (environ 1,55 Gio). Le rejeu natif des nouveaux effets reste ouvert.

## Rejeu du 23 décembre — arène et cœur

Le joueur confirme l'arène aventure terminée et le cœur récupéré. Les traces montrent l'entrée aventure à 19:03:50, la victoire du combat 1001 et 19692 à 19:08:28, puis la carte des restes 245631236. Un cœur 34975 est remis à 19:08:44 ; 19693 et la séquence native 1 suivent. Une seule remise/validation est observée dans la session. Le rendu du retrait et les cas de retour, reconnexion et clic répété restent ouverts ; toutes les mécaniques du boss ne sont pas qualifiées par cette seule victoire.

Le même cœur est consommé au barrage à 19:09:37 : 19694, apparition de Guira et scène 201. À 19:09:53, son acteur est retiré et 19695 validé. Ce sont des preuves de progression et de messages, sans confirmation du rendu graphique dans cette demande.

Retour Tiama : 19696 à 19:10:28.572. Lecture SQLite : quête active à 3253, objectifs 19689–19696 conservés, cœur absent après consommation. Aucun état de quête n'a été modifié par l'analyse. Prochain objectif : 19697 avec Joris. Reconnexion/redémarrage, visuels, premier Zuhul, statue et récompenses finales restent à qualifier. Les traces détaillées restent locales.
