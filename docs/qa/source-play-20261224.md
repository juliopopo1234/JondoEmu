# Source — jeu natif du 24 décembre 2026

Personnage de test ValidationBella, client 3.8.2.5 et serveur local de validation. Actions au clavier/souris dans le client ; aucune modification directe de la base ni validation administrative d'objectif. Téléportations admin utilisées pour revenir sur la terrasse après les défaites, rejoindre Tiama après victoire et rejoindre le départ de la porte Émeraude. Ces déplacements ne valident pas les trajets naturels correspondants.

## Essais et combat remporté

| Combat | Résultat | Durée du résultat | Périmètre |
|---|---|---:|---|
| 1001 | Défaite, 16:45:45 | 166 382 ms | Approche et ciblage mal maîtrisés ; Encoquillé non retiré à temps. |
| 1002 | Défaite, 16:53:03 | 122 528 ms | Nouvelle tentative de ciblage sans libération exécutée. |
| 1003 | Victoire, 17:02:31 | 398 665 ms | Contrôle de Joris, deux libérations, soutien puis frappe sur le corps. |

Les deux défaites ont affiché chacune une perte de 2 000 points d'énergie et un retour à Astrub, sans crédit 19697 ni gain d'XP/kamas. Les difficultés de ciblage et le temps des actions ne démontrent pas un défaut serveur. La cause immédiate de mort du personnage était l'enfermement non retiré ; l'annonce initiale attribuant la première défaite à la mort de Joris était prématurée.

Au combat 1003 :

- **16:57:59.319 et 17:01:14.565** : Joris −1 lance **33333, Précision d'Aguabrial**, sur ValidationBella ; les retraits d'Encoquillé sont observés dans le client. Le ciblage par portrait permet de sélectionner correctement l'alliée.
- **17:00:31.159** : **33334, Ardeur d'Ignemikhal**, lancé en critique sur l'alliée ; Puissance +500 affichée. Les autres sorts de Joris ne sont pas globalement qualifiés.
- **17:02:27.893** : **Brasier 33218**, critique, sur la **case 332 du corps rouge** ; le boss perd ses **720 PV**. Cette case reçoit le sort sans viser la case d'ancrage éloignée de Zuhul. Le mode créature a été activé pour faciliter la lecture ; le modèle spécial de Zuhul reste visible.
- **19697 à 17:02:31.337**, résultat de victoire à .396, retour à la terrasse **243013126** à .453. Joris a été tué avant la victoire ; sa survie n'est donc pas validée et n'a pas empêché le crédit observé.
- Gains ordinaires de ce combat : **1 284 XP, 110 kamas**, objets 20440/35033/34985 ×1 annoncés. Ils précèdent et se distinguent des récompenses de quête.

## Retour après combat encore incomplet

Joris ne propose plus le combat après victoire, mais seulement « attendre » et le rappel du groupe. Aucun retour vers Tiama n'a été proposé dans le dialogue observé ; le serveur ramène le joueur à la terrasse. Retour chez Tiama effectué par `.teleport 243139843`. Ce lot ne valide pas un retour automatique ou un passage naturel ; le relais de retour reste à compléter/vérifier.

## Tiama, récompense et suite

- Réponse **94468 à 17:04:57.565** : ligne 71500, quête encore active.
- **94486 à 17:05:05** : clôture de **2568 à .478/.483**, étape 3253 payée une fois à .500, **scène 40 à .534**. Statue Pourpre observée illuminée avec son œuf doré/orangé.
- XP : **5 711 645 251 → 5 721 095 249**, soit **9 449 998** ; kamas : **1 708 003 → 1 813 555**, soit **105 552**. Le journal annonce 6 299 999 XP avant le bonus serveur +50 % : 6 299 999 + floor(6 299 999 × 50 / 100) = 9 449 998. Les deux valeurs sont retrouvées en base.
- Fenêtre fermée puis Tiama rouverte à **17:05:44.875** : la ligne **71517** reprend, sans rejouer la récompense. Une seule clôture 2568 et un seul paiement 3253 dans la session. Pas de reconnexion ni redémarrage dans ce contrôle.
- **2569 commencée à 17:06:08.728**, après 94475 → 94479 → 94478.
- **Statue Pourpre 542982 utilisée à 17:06:17.301** : 243139843 → **244974849/282**, devant l'arène. Ce trajet est réellement cliqué dans le client.
- Déplacement admin au départ de la porte en [19,61], puis **porte Émeraude 542832 cliquée à 17:08:06.476**, vers **244187650/487** ; **19699 validé à 17:08:07.829**. Porte lumineuse et arrivée au Mont Émeraude observées. La marche depuis les statues jusqu'à la porte n'est pas qualifiée par ce raccourci admin.

## Point de reprise et limites

Personnage laissé en sécurité au Mont Émeraude **[18,60]**, carte **244187650**, case **487**. Quête 2568 terminée ; 2569 active, étape **3254**, **19699 acquis**, **19700** suivant : réunir les six pensées d'Elil.

Restent : tous les sorts/variantes de Joris, les niveaux/difficultés du boss, une victoire avec Joris vivant, les reprises/reconnexions, les retours sans admin, la persistance de la statue après reconnexion/redémarrage, la non-duplication par autres parcours et toute la suite de 2569. Les six pensées ne sont pas collectées dans cette séance. Aucun code ni contenu serveur modifié, aucun build/push effectué. Les journaux et instantanés SQLite restent locaux ; seuls ce bilan et ses limites sont versionnés.
