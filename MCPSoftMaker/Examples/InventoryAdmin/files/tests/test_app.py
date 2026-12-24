import pytest
from django.core.management import call_command

from app import APP_NAME
from app.models import Category, Item


@pytest.mark.django_db
def test_home_shows_the_items_to_order(client) -> None:
    category = Category.objects.create(name="Paper")
    Item.objects.create(name="Envelope", category=category, quantity=2, minimum=10, price="0.10")
    Item.objects.create(name="Notebook", category=category, quantity=20, minimum=5, price="3.00")
    page = client.get("/").content.decode()
    assert APP_NAME in page
    assert page.count("(order it)") == 1
    assert "60.20" in page


@pytest.mark.django_db
def test_the_database_matches_the_models() -> None:
    call_command("makemigrations", check=True, dry_run=True)
