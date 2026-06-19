using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "db_coddb", "codditt")]
[Table("TTDISTBAS")]
public partial class TTDISTBA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Cod. Distinta (cod. padre , se articolo particolare)
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string db_coddb { get; set; } = null!;

    /// <summary>
    /// Articolo fittizio/fantrasma (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string db_fantasma { get; set; } = null!;

    /// <summary>
    /// Fascia livello per lancio in step successivi (o lowlevelcode)
    /// </summary>
    public short db_fascialiv { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string db_gruppo { get; set; } = null!;

    /// <summary>
    /// nodo aperto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string db_flaperto { get; set; } = null!;

    /// <summary>
    /// nuovo nodo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string db_flnuovo { get; set; } = null!;

    /// <summary>
    /// nodo cancellato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string db_fldelete { get; set; } = null!;
}
