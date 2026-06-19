using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZRT_BANCHE_APP")]
public partial class ZRT_BANCHE_APP
{
    public int ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string COD { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? BANCA { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? AGENZIA { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? ABI { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? CAB { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? CC { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? SWIFT { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? BIC { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? IBAN { get; set; }
}
