using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("rel_cod", "rel_sw")]
[Table("release")]
public partial class release
{
    [Key]
    public short rel_cod { get; set; }

    public short rel_maior { get; set; }

    public short rel_minor { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? rel_pers { get; set; }

    /// <summary>
    /// prodotto (Business,  ecc)
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string rel_sw { get; set; } = null!;

    /// <summary>
    /// release  db framework compatibile
    /// </summary>
    public short rel_maiorc { get; set; }

    /// <summary>
    /// minor release  db framework compatibile
    /// </summary>
    public short rel_minorc { get; set; }

    /// <summary>
    /// agg. release  db framework compatibile
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? rel_persc { get; set; }

    /// <summary>
    /// S=database con struttura (tabelle, indici, campi, stored procedures, viste) personalizzata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? rel_dbpers { get; set; }
}
