use std::sync::{Mutex, MutexGuard};

#[derive(Clone, Debug, PartialEq)]
pub struct Ingredient {
    pub quantity: f64,
    pub unit: String,
    pub name: String,
}

#[derive(Clone, Debug)]
pub struct Recipe {
    pub id: usize,
    pub title: String,
    pub servings: u32,
    pub ingredients: Vec<Ingredient>,
    pub steps: String,
}

impl Recipe {
    /// The ingredients for another number of guests.
    pub fn ingredients_for(&self, guests: u32) -> Vec<Ingredient> {
        let factor = f64::from(guests) / f64::from(self.servings);
        self.ingredients
            .iter()
            .map(|i| Ingredient {
                quantity: i.quantity * factor,
                ..i.clone()
            })
            .collect()
    }
}

impl Ingredient {
    /// Two decimals at most, without useless zeros.
    pub fn amount(&self) -> String {
        let text = format!("{:.2}", self.quantity);
        text.trim_end_matches('0').trim_end_matches('.').to_owned()
    }
}

/// Reads one ingredient a line: "250 g flour", "2 pieces eggs". The unit is always written.
pub fn read_ingredients(text: &str) -> Result<Vec<Ingredient>, String> {
    let lines = text.lines().map(str::trim).filter(|l| !l.is_empty());
    let ingredients: Vec<_> = lines
        .map(|line| {
            let mut words = line.splitn(3, ' ');
            let quantity = words.next().and_then(|w| w.replace(',', ".").parse().ok());
            match (quantity, words.next(), words.next()) {
                (Some(quantity), Some(unit), Some(name))
                    if (0.0..=100_000.0).contains(&quantity) =>
                {
                    Ok(Ingredient {
                        quantity,
                        unit: unit.to_owned(),
                        name: name.to_owned(),
                    })
                }
                _ => Err(format!("\"{line}\": write a quantity, a unit and a name.")),
            }
        })
        .collect::<Result<_, _>>()?;
    if ingredients.is_empty() {
        return Err("Write at least one ingredient.".to_owned());
    }
    Ok(ingredients)
}

/// The recipes, in memory. They come back to the two examples at each start.
pub struct RecipeBook(Mutex<Vec<Recipe>>);

impl RecipeBook {
    fn recipes(&self) -> MutexGuard<'_, Vec<Recipe>> {
        self.0.lock().expect("the recipes are readable")
    }

    pub fn search(&self, text: &str) -> Vec<Recipe> {
        let text = text.trim().to_lowercase();
        let found = |r: &&Recipe| {
            r.title.to_lowercase().contains(&text)
                || r.ingredients
                    .iter()
                    .any(|i| i.name.to_lowercase().contains(&text))
        };
        self.recipes().iter().filter(found).cloned().collect()
    }

    pub fn find(&self, id: usize) -> Option<Recipe> {
        self.recipes().iter().find(|r| r.id == id).cloned()
    }

    pub fn add(
        &self,
        title: &str,
        servings: u32,
        ingredients: &str,
        steps: &str,
    ) -> Result<usize, String> {
        let title = title.trim();
        if title.is_empty() || title.chars().count() > 80 {
            return Err("The title has 1 to 80 characters.".to_owned());
        }
        if !(1..=50).contains(&servings) {
            return Err("A recipe serves 1 to 50 people.".to_owned());
        }
        let ingredients = read_ingredients(ingredients)?;
        let mut recipes = self.recipes();
        let id = recipes.len() + 1;
        recipes.push(Recipe {
            id,
            title: title.to_owned(),
            servings,
            ingredients,
            steps: steps.trim().to_owned(),
        });
        Ok(id)
    }
}

impl Default for RecipeBook {
    fn default() -> Self {
        let book = Self(Mutex::default());
        for (title, servings, ingredients, steps) in [
            (
                "Pancakes",
                4,
                "250 g flour\n4 pieces eggs\n0.5 l milk\n50 g butter",
                "Mix the flour and the eggs.\nAdd the milk little by little, then the melted butter.\nCook each pancake for one minute on each side.",
            ),
            (
                "Tomato soup",
                2,
                "600 g tomatoes\n1 piece onion\n2 spoons olive oil\n0.3 l water",
                "Cook the onion in the oil.\nAdd the tomatoes and the water, and cook for 20 minutes.\nMix, then add salt and pepper.",
            ),
        ] {
            book.add(title, servings, ingredients, steps)
                .expect("the examples are right");
        }
        book
    }
}
