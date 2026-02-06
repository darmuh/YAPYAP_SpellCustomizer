# YAPYAP Spell Customizer

**Add custom localizations for any spell in any language!**

- This mod reads YAPYAP's localization keys and generates localization configurations for each language that YAPYAP has a localization for.
- The configuration items are then handed to [YapLocalizer](https://github.com/darmuh/YapLocalizer) in order to override the localization.
- See Configuration Options setting on setup options.

### Configuration Options

 - ``Generate <LANGUAGE> Config Section`` This configuration item determines whether the configuration section containing the specified language's keys is created (and subsequent configuration items).
 - ``Remove Orphaned Entries`` When this configuration item is enabled, old configs that are not in use will be deleted during the next configuration generation.
 
 *NOTE: The generated configuration items will be parsed into a readable command format (numbers, special character, etc. will be removed)*
 **WARNING: Changing the number of words in a command may introduce issues with the game**


### Screenshots

<img src="https://github.com/darmuh/YAPYAP_SpellCustomizer/blob/master/images/book1.jpg?raw=true" width="100%">
<img src="https://github.com/darmuh/YAPYAP_SpellCustomizer/blob/master/images/book2.jpg?raw=true" width="100%">
<img src="https://github.com/darmuh/YAPYAP_SpellCustomizer/blob/master/images/book3.jpg?raw=true" width="100%">