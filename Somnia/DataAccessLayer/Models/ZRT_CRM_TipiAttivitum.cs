using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "CodTipo")]
public partial class ZRT_CRM_TipiAttivitum
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int CodTipo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DescTipo { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Oggetto { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? InvEmail { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Stato { get; set; }

    public int? DefGruppo { get; set; }

    public int? ModStatoLeds { get; set; }

    public int? DataPiùgg { get; set; }

    public int? Anno { get; set; }
}
