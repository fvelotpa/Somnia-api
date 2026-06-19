using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Parametri per eleborazioni schedulate estrazione dati datawarehose (DWH)
/// </summary>
[Table("tabscen")]
public partial class tabscen
{
    /// <summary>
    /// id scenario (1=vendite/acq/ordini/impegni, 2= ... ecc.)
    /// </summary>
    [Key]
    public short tb_codscen { get; set; }

    /// <summary>
    /// descr. scenario (per i range dal 501 in poi, scenari personalizzati)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desscen { get; set; }

    /// <summary>
    /// elabora i dati di quello scenario? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_elabora { get; set; } = null!;

    /// <summary>
    /// indicatore parametrico data inziale elaborazione (vedi doc a parte , es 0=data odierna, -1 =ieri, 1 = domani , ecc)
    /// </summary>
    public short tb_da { get; set; }

    /// <summary>
    /// indicatore parametrico data finale elaborazione (idem cs)
    /// </summary>
    public short tb_a { get; set; }

    /// <summary>
    /// Clausola FROM per gli scenari custom
    /// </summary>
    [Unicode(false)]
    public string? tb_from { get; set; }

    /// <summary>
    /// Clausola ORDER per gli scenari custom
    /// </summary>
    [Unicode(false)]
    public string? tb_order { get; set; }
}
