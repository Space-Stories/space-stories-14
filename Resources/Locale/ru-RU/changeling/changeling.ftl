# antag selection
roles-antag-changeling-name = Генокрад
roles-antag-changeling-objective = Умный хищник, приобретающий личности своих жертв.

# devour
changeling-devour-attempt-failed-cannot-devour = Мы не можем поглотить это!
changeling-devour-attempt-failed-already-devoured = Мы уже поглотили это тело!
changeling-devour-attempt-failed-devoured-recently = Это тело слишком изуродовано, его нельзя поглотить!
changeling-devour-attempt-failed-not-dead = Это тело ещё живо! Мы не можем его поглотить!
changeling-devour-attempt-failed-rotting = У этого трупа только гниющая биомасса.
changeling-devour-attempt-failed-protected = Биомасса этой жертвы защищена бронёй!
changeling-devour-attempt-failed-no-space = Мы превысили максимально допустимое количество личностей!

changeling-devour-begin-windup-self = Наша жуткая пасть раскрывается с неземным голодом.
changeling-devour-begin-windup-others = { CAPITALIZE(POSS-ADJ($user)) } жуткая пасть раскрывается с неземным голодом.
changeling-devour-begin-consume-self = Наша жуткая пасть глубоко впивается в жертву.
changeling-devour-begin-consume-others = { CAPITALIZE(POSS-ADJ($user)) } жуткая пасть глубоко впивается в жертву.
changeling-devour-consume-complete-self = Наша жуткая пасть скрывается, биомасса поглощена.
changeling-devour-consume-complete-others = { CAPITALIZE(POSS-ADJ($user)) } жуткая пасть прячется.

changeling-devour-doafter-windup = [color=red]{ CAPITALIZE(POSS-ADJ($user)) } face is splitting open, preparing to feast![/color]
changeling-devour-doafter = [color=red]{ CAPITALIZE(SUBJECT($user)) } { CONJUGATE-BE($user) } tearing into the flesh of { $target }![/color]

# transformation
changeling-transform-attempt-self = Наши кости хрустят, мышцы рвутся, одна плоть превращается в другую.
changeling-transform-attempt-others = { CAPITALIZE(POSS-ADJ($user)) } кости хрустят, мышцы рвутся, тело превращается в другое.

changeling-transform-doafter = [color=red]The surface of { POSS-ADJ($user) } skin is melting, taking another shape.[/color]

# transformation BUI
changeling-transform-bui-select-entity = { $entity }
changeling-transform-bui-drop-identity-menu = Избавиться от поглощённой личности.
changeling-transform-bui-drop-identity-entity = Избавиться от { $entity }
changeling-transform-bui-drop-identity-entity-popup = Мы избавились от личности { $entity }.
changeling-transform-bui-drop-identity-cannot-drop = Мы не можем избавиться от текущей личности.

# voice mimicry
changeling-voice-mimic-window-title = Подражание голоса

# flesh clothing
changeling-flesh-clothing-removed-popop = { CAPITALIZE(THE($item)) } распадается на мясистые куски!
changeling-flesh-clothing-examine-wearer = [color=crimson]Этот предмет замаскированная часть вашего тела. Он исчезнет, если вы его снимете![/color]
changeling-flesh-clothing-alert-name = Одежда из плоти
changeling-flesh-clothing-alert-desc = Нажмите, чтобы переключить имитацию одежды.

# biodegrade
changeling-biodegrade-used-popup = { CAPITALIZE(THE($user)) } извергает кислоту на { POSS-ADJ($user) } { $restraint }!
changeling-biodegrade-used-popup-self = Мы извергаем кислоту на { $restraint }!

# last resort
changeling-takeover-not-dead = Это тело не мертво! Мы не можем заразить его.
changeling-takeover-is-changeling = Это тело отвергает наши попытки завладеть им!
changeling-takeover-start-others = { CAPITALIZE(THE($user)) } начинает залезать в тело!
changeling-takeover-doafter = [color=red]{ CAPITALIZE(SUBJECT($user)) } { CONJUGATE-BE($user) } crawling inside of { $target }![/color]

# stings
changeling-sting-success = Мы незаметно жалим { THE($target) }!
changeling-sting-hemotoxin = You feel sharp pain in your chest!

# mindshield
changeling-fake-mindshield-enabled = Мы излучаем сигналы, имитирующие защиту разума.
changeling-fake-mindshield-disabled = Мы прекращаем излучать сигналы, имитирующие защиту разума.

# chemicals
changeling-not-enough-chemicals = У нас недостаточно химикатов.

# other
changeling-action-fail-generic = We cannot do this right now.
changeling-paused-map-name = Карта хранения личностей генокрада
changeling-cocoon-success = We encase { THE($target) } in a fleshy tomb.
changeling-cocoon-doafter = [color=red]{ CAPITALIZE(SUBJECT($user)) } { CONJUGATE-BE($user) } covering { THE($target) } in a fleshy mass![/color]

# horror transformation
changeling-horror-alert-time-name = Remaining time
changeling-horror-alert-time-desc = When this counter reaches 0, we will have exhausted our strength.
changeling-horror-force-transform-self = Our energy depleted, we cannot maintain this form anymore.
changeling-horror-force-transform-others = { CAPITALIZE(POSS-ADJ($user)) } flesh rapidly shrivels away and dies.
changeling-horror-transform-fail = We do not have enough DNA stored to reveal ourselves.
