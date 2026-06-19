using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_leads_cla5
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int le_codlead { get; set; }

    public int le_codleaddest { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string le_codcla5 { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? le_descla5 { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string le_codcla1 { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string le_codcla2 { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string le_codcla3 { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string le_codcla4 { get; set; } = null!;
}
