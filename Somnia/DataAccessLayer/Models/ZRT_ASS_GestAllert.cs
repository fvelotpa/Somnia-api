using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "IdAllert")]
[Table("ZRT_ASS_GestAllert")]
public partial class ZRT_ASS_GestAllert
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int IdAllert { get; set; }

    public int? IdTipAtt { get; set; }

    public int? FLResp { get; set; }

    public int? FLTeam { get; set; }

    public int? FLUtente { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Oggetto { get; set; }

    [Unicode(false)]
    public string? Descrizione { get; set; }

    public int? Mail { get; set; }

    public int? TipoAttEs { get; set; }
}
