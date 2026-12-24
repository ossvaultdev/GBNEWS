from django.contrib import admin

from app.models import Category, Item

admin.site.register(Category)


@admin.register(Item)
class ItemAdmin(admin.ModelAdmin):
    list_display = ["name", "category", "quantity", "minimum", "price", "low"]
    list_editable = ["quantity"]
    list_filter = ["category"]
    search_fields = ["name"]

    @admin.display(boolean=True, description="enough")
    def low(self, item: Item) -> bool:
        return not item.is_low
