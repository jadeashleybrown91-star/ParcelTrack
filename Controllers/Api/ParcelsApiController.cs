
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParcelTrack.Data;
using ParcelTrack.Filters;
using ParcelTrack.Models;
using ParcelTrack.Services;
using ParcelTrack.Validation;

namespace ParcelTrack.Controllers;

[ApiController]
[Route("api/parcels")]
public class ParcelsApiController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IDeliveryFeeCalculator _feeCalculator;

    public ParcelsApiController(AppDbContext db, IDeliveryFeeCalculator feeCalculator)
    {
        _db = db;
        _feeCalculator = feeCalculator;
    }

    // GET /api/parcels
    [HttpGet]
    public IActionResult GetAll()
    {
        var parcels = _db.Parcels.Include(p => p.Branch).ToList();
        var result = parcels.Select(p => new ParcelDto
        {
            Id = p.Id,
            TrackingCode = p.TrackingCode ?? "",
            Recipient = p.Recipient ?? "",
            WeightKg = p.WeightKg,
            Status = p.Status ?? "",
            BranchId = p.BranchId ,
            Parish = p.Branch != null ? p.Branch.Parish : "",
            DeliveryFee = _feeCalculator.CalculateFee((decimal)p.WeightKg, p.Branch != null ? p.Branch.Parish : "")
        }).ToList();
        return Ok(result);
    }

    // GET /api/parcels/3
    [HttpGet("{id:int}")]
    public IActionResult GetOne(int id)
    {
        var p = _db.Parcels.Include(x => x.Branch).FirstOrDefault(x => x.Id == id);
        if (p == null) return NotFound();
        return Ok(new ParcelDto
        {
            Id = p.Id,
            TrackingCode = p.TrackingCode ?? "",
            Recipient = p.Recipient ?? "",
            WeightKg = p.WeightKg,
            Status = p.Status ?? "",
            BranchId = p.BranchId,
            Parish = p.Branch != null ? p.Branch.Parish : "",
            DeliveryFee = _feeCalculator.CalculateFee((decimal)p.WeightKg, p.Branch != null ? p.Branch.Parish : "")
        });
    }

    // POST /api/parcels
    [HttpPost]
    [RequireClient]
    [Authorize(Roles = "Staff,Admin")]
    public IActionResult Create([FromBody] ParcelInput input)
    {
        var parcel = new Parcel
        {
            TrackingCode = input.TrackingCode,
            Recipient = input.Recipient,
            WeightKg = input.WeightKg,
            Status = input.Status,
            BranchId = input.BranchId
        };
        _db.Parcels.Add(parcel);
        try
        {
            _db.SaveChanges();
        }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "Another parcel already has that tracking code, or there is no such branch" });
        }
        return CreatedAtAction(nameof(GetOne), new { id = parcel.Id }, parcel);
    }

    // PUT /api/parcels/2
    [HttpPut("{id:int}")]
    [RequireClient]
    [Authorize(Roles = "Staff,Admin")]
    public IActionResult Update(int id, [FromBody] ParcelInput input)
    {
        var parcel = _db.Parcels.Find(id);
        if (parcel == null) return NotFound();

        parcel.TrackingCode = input.TrackingCode;
        parcel.Recipient = input.Recipient;
        parcel.WeightKg = input.WeightKg;
        parcel.Status = input.Status;
        parcel.BranchId = input.BranchId;

        try
        {
            _db.SaveChanges();
        }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "Another parcel already has that tracking code, or there is no such branch" });
        }
        return NoContent();
    }

    // DELETE /api/parcels/5
    [HttpDelete("{id:int}")]
    [RequireClient]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        Parcel? parcel = _db.Parcels.Find(id);
        if (parcel == null)
        {
            return NotFound();
        }
        _db.Parcels.Remove(parcel);
        _db.SaveChanges();
        return NoContent();
    }
}

public class ParcelDto
{
    public int Id { get; set; }
    public string TrackingCode { get; set; } = "";
    public string Recipient { get; set; } = "";
    public double WeightKg { get; set; }
    public string Status { get; set; } = "";
    public int BranchId { get; set; }
    public string Parish { get; set; } = "";
    public decimal DeliveryFee { get; set; }
}

public class ParcelInput
{
    [Required]
    [TrackingCode]
    public string TrackingCode { get; set; } = "";

    [Required]
    public string Recipient { get; set; } = "";

    public double WeightKg { get; set; }

    [Required]
    public string Status { get; set; } = "";

    public int BranchId { get; set; }
}