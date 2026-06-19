using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "im_opnome")]
public partial class reimper
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Nome operatore
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string im_opnome { get; set; } = null!;

    /// <summary>
    /// Codice Punto Cassa
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string im_codrepc { get; set; } = null!;

    /// <summary>
    /// Ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? im_ultagg { get; set; }
}
