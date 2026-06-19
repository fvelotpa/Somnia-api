using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Gruppi voci finanziarie DSCR
/// </summary>
[Table("tabdcvg")]
public partial class tabdcvg
{
    /// <summary>
    /// Codice
    /// </summary>
    [Key]
    public short tb_coddcvg { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tb_desdcvg { get; set; } = null!;

    /// <summary>
    /// Classificazione (T=Tasse da pagare I=Interessi da pagare Q=Quote mutui/finanziamenti da restituire D=Debiti e fisco scaduti/rateizzati E=Entrate di liquidità U=Uscite di liquidità)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_classdcvg { get; set; } = null!;
}
