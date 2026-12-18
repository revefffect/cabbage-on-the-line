# Cabbage on the Line

Спасти капусту!

Антон Куликов

В соседней деревне град побил всю капусту, а торговец обещал привезти пять кочанов к ужину. У его тележки треснула ось, поэтому вам нужно успеть собрать капусту, пока тележка не развалилась.

![Геймплей](Docs/gameplay.gif)

Чтобы запустить игру, откройте сцену [Market.unity](Assets/Scenes/Market.unity) в Unity и нажмите Play.

Для движения используйте WASD или стрелки. Нажмите E рядом с сундуком, чтобы открыть или закрыть его, а рядом с тележкой, чтобы разгрузить сумку.

В начале раунда [Round](Assets/Scripts/Round.cs) вызывает [ChestSpawner](Assets/Scripts/ChestSpawner.cs), который расставляет девять сундуков и распределяет между ними капусту и инструменты. В сумке три места, и если она заполнена, предмет останется в сундуке.

Тележка постепенно теряет прочность, а найденные инструменты позволяют её починить. Чтобы победить, доставьте торговцу пять кочанов до поломки.

Модели и интерфейс взяты из наборов Kenney [Fantasy Town Kit](Assets/Art/Kenney/Town), [Nature Kit](Assets/Art/Kenney/Nature), [Mini Characters](Assets/Art/Kenney/Characters), [Food Kit](Assets/Art/Kenney/Food), [Survival Kit](Assets/Art/Kenney/Survival) и [UI Pack Adventure](Assets/Art/Kenney/UI). Портреты сделаны в ImageGen.
