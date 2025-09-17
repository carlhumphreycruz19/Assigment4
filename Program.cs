[HttpPost]
[ValidateAntiForgeryToken]
public ActionResult Create([Bind(Include = "Id,FirstName,LastName,...,Quote")] Insuree insuree)
{
    if (ModelState.IsValid)
    {
        db.Insurees.Add(insuree);
        db.SaveChanges();
        return RedirectToAction("Index");
    }

    return View(insuree);

}
private decimal CalculateQuote(Insuree insuree)
{
    decimal quote = 50; // base price

    // Calculate age
    int age = DateTime.Now.Year - insuree.DateOfBirth.Year;
    if (insuree.DateOfBirth > DateTime.Now.AddYears(-age)) age--;

    // Age-based adjustments
    if (age <= 18)
        quote += 100;
    else if (age >= 19 && age <= 25)
        quote += 50;
    else if (age >= 26)
        quote += 25;

    // Car year adjustments
    if (insuree.CarYear < 2000)
        quote += 25;
    if (insuree.CarYear > 2015)
        quote += 25;

    // Car make/model adjustments
    if (insuree.CarMake.ToLower() == "porsche")
        quote += 25;
    if (insuree.CarMake.ToLower() == "porsche" && insuree.CarModel.ToLower() == "911 carrera")
        quote += 25;

    // Speeding tickets
    quote += insuree.SpeedingTickets * 10;

    // DUI adjustment
    if (insuree.DUI)
        quote *= 1.25m;

    // Full coverage adjustment
    if (insuree.CoverageType.ToLower() == "full")
        quote *= 1.50m;

    return quote;
}
[HttpPost]
[ValidateAntiForgeryToken]
public ActionResult Create([Bind(Include = "Id,FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,CoverageType")] Insuree insuree)
{
    if (ModelState.IsValid)
    {
        // Calculate the quote before saving
        insuree.Quote = CalculateQuote(insuree);

        db.Insurees.Add(insuree);
        db.SaveChanges();
        return RedirectToAction("Index");
    }

    return View(insuree);
}
@* Remove this line *@
@Html.EditorFor(model => model.Quote)
    @model IEnumerable<YourNamespace.Models.Insuree>

<h2>Admin View - All Quotes</h2>

<table class= "table" >
    < tr >
        < th > First Name </ th >
        < th > Last Name </ th >
        < th > Email </ th >
        < th > Quote </ th >
    </ tr >

@foreach(var insuree in Model)
{
    < tr >
        < td > @insuree.FirstName </ td >
        < td > @insuree.LastName </ td >
        < td > @insuree.EmailAddress </ td >
        < td > @insuree.Quote.ToString("C") </ td >
    </ tr >
}
</ table >
    public ActionResult Admin()
{
    var insurees = db.Insurees.ToList();
    return View(insurees);
}




