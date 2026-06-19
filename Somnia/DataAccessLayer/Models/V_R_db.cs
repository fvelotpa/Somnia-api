using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_R_db
{
    public int? liv { get; set; }

    public int? id { get; set; }

    public double Pos { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string CodDB { get; set; } = null!;

    public double Riga { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string CodCOmp { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string? Alias { get; set; }

    [StringLength(50)]
    public string CodDBCENT { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string Descrizione { get; set; } = null!;

    public double QTA { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Tavola { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Bollatura { get; set; }
}
