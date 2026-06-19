using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Note registrazioni prima nota
/// </summary>
[PrimaryKey("py_datreg", "py_numreg", "codditt")]
[Table("pnnote")]
public partial class pnnote
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Data registrazione
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime py_datreg { get; set; }

    /// <summary>
    /// Numero Registrazione
    /// </summary>
    [Key]
    public int py_numreg { get; set; }

    /// <summary>
    /// Note (1. riga)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? py_note_1 { get; set; }

    /// <summary>
    /// Note (2.a riga)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? py_note_2 { get; set; }

    /// <summary>
    /// Note (3.a riga)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? py_note_3 { get; set; }

    /// <summary>
    /// Note (4.a riga)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? py_note_4 { get; set; }

    /// <summary>
    /// Note (5.a riga)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? py_note_5 { get; set; }

    /// <summary>
    /// Note (6.a riga)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? py_note_6 { get; set; }

    /// <summary>
    /// Note (7.a riga)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? py_note_7 { get; set; }

    /// <summary>
    /// Note (8.a riga) - se modulo RSM attivo contiene dati per elenchi RSM cee e extracee separati da ; (iso dogana, cod dogana, dazio TDC, dazio TDE)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? py_note_8 { get; set; }

    /// <summary>
    /// Numero documento ricevuto completo (vedi telecom/enel/...) usato dalla fatturazione ellettronica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? py_numdocex { get; set; }

    /// <summary>
    /// Codice conto cliente/fornitore estero
    /// </summary>
    public int py_contoest { get; set; }
}
