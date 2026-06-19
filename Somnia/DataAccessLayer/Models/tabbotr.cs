using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Bolli su tratte
/// </summary>
[Table("tabbotr")]
public partial class tabbotr
{
    /// <summary>
    /// Cod (1 sempre)
    /// </summary>
    [Key]
    public short tb_codbotr { get; set; }

    /// <summary>
    /// % bolli su tratte italia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_botrita { get; set; }

    /// <summary>
    /// % bolli su tratte estero
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_botrest { get; set; }

    /// <summary>
    /// Minimo importo bolli
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_minimo { get; set; }

    /// <summary>
    /// Arrotondamento
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_arrot { get; set; }

    /// <summary>
    /// Primo cod. esenzione fatt. esenti
    /// </summary>
    public short tb_codesb_1 { get; set; }

    /// <summary>
    /// sec. cod. esenzione fatt. esenti
    /// </summary>
    public short tb_codesb_2 { get; set; }

    /// <summary>
    /// terzo cod. esenzione fatt. esenti
    /// </summary>
    public short tb_codesb_3 { get; set; }

    /// <summary>
    /// quarto cod. esenzione fatt. esenti
    /// </summary>
    public short tb_codesb_4 { get; set; }

    /// <summary>
    /// Importo bollo su fatture esenti corrente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_impboes { get; set; }

    /// <summary>
    /// Importo minimo fattura per applicaz. bollo su fatt esenti corrente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_impftes { get; set; }

    /// <summary>
    /// 5°  cod. esenzione fatt. esenti
    /// </summary>
    public short tb_codesb_5 { get; set; }

    /// <summary>
    /// 6°  cod. esenzione fatt. esenti
    /// </summary>
    public short tb_codesb_6 { get; set; }

    /// <summary>
    /// 7°  cod. esenzione fatt. esenti
    /// </summary>
    public short tb_codesb_7 { get; set; }

    /// <summary>
    /// 8°  cod. esenzione fatt. esenti
    /// </summary>
    public short tb_codesb_8 { get; set; }

    /// <summary>
    /// Data fine validità utilizzo campi tb_impboes1/tb_impftes1, dopo questa data vengono letti quelli correnti
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datfinimpboes { get; set; }

    /// <summary>
    /// Importo bollo su fatture esenti fino alla data tb_datfinimpboes
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_impboes1 { get; set; }

    /// <summary>
    /// Importo minimo fattura per applicaz. bollo su fatt esenti fino alla data tb_datfinimpboes
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_impftes1 { get; set; }

    /// <summary>
    /// Nono cod. esenzione fatt. esenti
    /// </summary>
    public short tb_codesb_9 { get; set; }

    /// <summary>
    /// Decimo cod. esenzione fatt. esenti
    /// </summary>
    public short tb_codesb_10 { get; set; }

    /// <summary>
    /// Undicesimo cod. esenzione fatt. esenti
    /// </summary>
    public short tb_codesb_11 { get; set; }

    /// <summary>
    /// Dodicesimo cod. esenzione fatt. esenti
    /// </summary>
    public short tb_codesb_12 { get; set; }

    /// <summary>
    /// Tredicesimo cod. esenzione fatt. esenti
    /// </summary>
    public short tb_codesb_13 { get; set; }

    /// <summary>
    /// Quattordicesimo cod. esenzione fatt. esenti
    /// </summary>
    public short tb_codesb_14 { get; set; }

    /// <summary>
    /// Quindicesimo cod. esenzione fatt. esenti
    /// </summary>
    public short tb_codesb_15 { get; set; }

    /// <summary>
    /// Sedicesimo cod. esenzione fatt. esenti
    /// </summary>
    public short tb_codesb_16 { get; set; }
}
