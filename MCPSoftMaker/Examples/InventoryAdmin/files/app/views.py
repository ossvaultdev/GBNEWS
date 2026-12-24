from django.db.models import DecimalField, F, Sum
from django.http import HttpRequest, HttpResponse
from django.shortcuts import render

from app import APP_NAME
from app.models import Item


def home(request: HttpRequest) -> HttpResponse:
    items = Item.objects.select_related("category")
    value = items.aggregate(total=Sum(F("quantity") * F("price"), output_field=DecimalField()))["total"] or 0
    return render(request, "home.html", {"name": APP_NAME, "items": items, "value": value})
