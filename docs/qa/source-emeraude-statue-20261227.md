# Source — illumination de la statue Émeraude, 27 décembre 2026

Le Dofus de la statue de la Vagabonde restait éteint après la fin de **Un vent de liberté (2569)**. Le passage était déjà conditionné à la quête terminée, mais aucune scène d'illumination n'était reliée à cette fin ni à l'arrivée sur la place.

## Correction publiée

- `content/npcs/dialogues.json` : la réponse finale de Tiama **94487**, qui achève **19706**, joue désormais la scène native **20 — Emeraude_OK**. Ses critères, sa progression et ses récompenses sont inchangés.
- `content/maps/stagings.json` : sur **243139843**, l'arrivée restaure cette scène à son état final uniquement avec **Qf=2569**. Cela couvre les personnages ayant déjà terminé, les retours sur la carte et son chargement après reconnexion.

La scène et ses cibles proviennent de l'extraction locale des données du client 3.8.2.5 : objet Émeraude activé, lumière et particules. Aucun identifiant d'animation n'est déduit de sa couleur.

Seuls ces deux fichiers de contenu ont été copiés dans `TestRepo-3.8.2.5/Serveur`. Application par la commande existante `.reload`, achevée à **12:38:35.899**, puis rafraîchissement de la carte par `.goto ValidationBella`, à la même position. Ce lot n'exige aucune recompilation : le binaire Release installé et le processus serveur **1832** restent identiques. Aucun redémarrage du serveur ni du client.

## Résultat réellement observé

- **12:38:58.221** : `StagingEvent`, scène **20**, progression **100**, intensité **100**, après l'annonce de la carte. La scène **40** déjà acquise reste envoyée.
- Dans le client : Dofus **vert, lumineux et visible** sur la statue de la Vagabonde. ValidationBella reste sur la carte **243139843**, case **262**, avec le suivi de **En quête de ses racines**.
- Contrôle en lecture seule avant/après : mêmes journal de quêtes, objets/UID/quantités, position, XP et kamas. Aucune nouvelle récompense ni réinitialisation de quête.
- Contrôles structurels : les deux seules différences sémantiques par rapport à la sauvegarde préalable sont l'ajout de l'arrivée et de la scène à la réponse finale. Critères, objectifs, récompenses et autres dialogues inchangés. Empreintes du contenu publié vérifiées ; les 21 fichiers de travaux locaux étrangers à ce correctif sont inchangés.

## Limites de validation

La restauration graphique d'une quête déjà achevée est observée dans le client. Le **premier déclenchement animé pendant la réponse finale 94487** reste à rejouer sur un autre personnage ou une copie isolée : la quête du joueur n'a pas été reculée. Une vraie déconnexion/reconnexion et l'utilisation complète du raccourci Émeraude ne sont pas déclarées testées par ce lot.

Les vérifications de ce lot sont des contrôles de contenu et une observation native ; aucune nouvelle campagne de tests .NET n'est revendiquée. Sauvegardes et preuves détaillées conservées localement dans `Archives-maintenance/20261227-source-emeraude-statue` ; aucun dossier temporaire de compilation créé, aucun push effectué.
