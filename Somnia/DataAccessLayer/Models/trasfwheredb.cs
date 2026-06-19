using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("trasfwheredb")]
public partial class trasfwheredb
{
    /// <summary>
    /// Riferimento chiave TRASFTABDB
    /// </summary>
    [Key]
    public int tw_tsid { get; set; }

    /// <summary>
    /// Q =Query SQL o C = Composizione guidata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tw_tipo { get; set; } = null!;

    /// <summary>
    /// Filtro WHERE scritto in SQL (solo se tw_tipo = Query SQL)
    /// </summary>
    [Unicode(false)]
    public string? tw_sql { get; set; }

    /// <summary>
    /// Legame tra operatori (ES: 1 AND 2 AND 3, da qui solo composizione guidata)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tw_operatori { get; set; }

    /// <summary>
    /// Descrizione campo primo filtro utente
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tw_descam1 { get; set; }

    /// <summary>
    /// Descrizione campo primo filtro utente
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tw_descam2 { get; set; }

    /// <summary>
    /// Descrizione campo primo filtro utente
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tw_descam3 { get; set; }

    /// <summary>
    /// Descrizione campo primo filtro utente
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tw_descam4 { get; set; }

    /// <summary>
    /// Descrizione campo primo filtro utente
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tw_descam5 { get; set; }

    /// <summary>
    /// Valore predefinito per campo primo filtro utente
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tw_val1 { get; set; }

    /// <summary>
    /// Valore predefinito per campo primo filtro utente
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tw_val2 { get; set; }

    /// <summary>
    /// Valore predefinito per campo primo filtro utente
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tw_val3 { get; set; }

    /// <summary>
    /// Valore predefinito per campo primo filtro utente
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tw_val4 { get; set; }

    /// <summary>
    /// Valore predefinito per campo primo filtro utente
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tw_val5 { get; set; }

    /// <summary>
    /// Operatore 1
    /// </summary>
    [StringLength(13)]
    [Unicode(false)]
    public string? tw_op1 { get; set; }

    /// <summary>
    /// Operatore 2
    /// </summary>
    [StringLength(13)]
    [Unicode(false)]
    public string? tw_op2 { get; set; }

    /// <summary>
    /// Operatore 3
    /// </summary>
    [StringLength(13)]
    [Unicode(false)]
    public string? tw_op3 { get; set; }

    /// <summary>
    /// Operatore 4
    /// </summary>
    [StringLength(13)]
    [Unicode(false)]
    public string? tw_op4 { get; set; }

    /// <summary>
    /// Operatore 5
    /// </summary>
    [StringLength(13)]
    [Unicode(false)]
    public string? tw_op5 { get; set; }

    /// <summary>
    /// Tipo del campo primo filtro utente
    /// </summary>
    public short tw_tipo1 { get; set; }

    /// <summary>
    /// Tipo del campo primo filtro utente
    /// </summary>
    public short tw_tipo2 { get; set; }

    /// <summary>
    /// Tipo del campo primo filtro utente
    /// </summary>
    public short tw_tipo3 { get; set; }

    /// <summary>
    /// Tipo del campo primo filtro utente
    /// </summary>
    public short tw_tipo4 { get; set; }

    /// <summary>
    /// Tipo del campo primo filtro utente
    /// </summary>
    public short tw_tipo5 { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? tw_column1 { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? tw_column2 { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? tw_column3 { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? tw_column4 { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? tw_column5 { get; set; }
}
