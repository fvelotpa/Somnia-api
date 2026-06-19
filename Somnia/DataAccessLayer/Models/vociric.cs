using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Voci riclassificazioni tabellari
/// </summary>
[PrimaryKey("vr_codtric", "vr_codvric")]
[Table("vociric")]
public partial class vociric
{
    /// <summary>
    /// Codice tipo riclassificazione
    /// </summary>
    [Key]
    public short vr_codtric { get; set; }

    /// <summary>
    /// Voce riclasificazione (riga)
    /// </summary>
    [Key]
    public int vr_codvric { get; set; }

    /// <summary>
    /// Ordinamento in stampa
    /// </summary>
    [StringLength(7)]
    [Unicode(false)]
    public string vr_order { get; set; } = null!;

    /// <summary>
    /// Descrizione voce
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? vr_desvric { get; set; }

    /// <summary>
    /// Rilancio (cod. alfanum. per prospetti fiscali e telematici)
    /// </summary>
    [StringLength(9)]
    [Unicode(false)]
    public string? vr_rilanc { get; set; }

    /// <summary>
    /// Tipo voce E=elementare, T=totale/calcolato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vr_tipovoce { get; set; } = null!;

    /// <summary>
    /// Numero totalizzatore da stampare (0-100) ; &lt;&gt;0 se voce di tipo T
    /// </summary>
    public short vr_numtot { get; set; }

    /// <summary>
    /// Numero primo totalizzatore  da incrementare  (0-100)  (per le voci elementari/totalizzatori)
    /// </summary>
    public short vr_inctot1 { get; set; }

    /// <summary>
    /// Numero secondo totalizzatore  da incrementare  (0-100)  (per le voci elementari/totalizzatori)
    /// </summary>
    public short vr_inctot2 { get; set; }

    /// <summary>
    /// Numero terzo  totalizzatore  da incrementare  (0-100)  (per le voci elementari/totalizzatori)
    /// </summary>
    public short vr_inctot3 { get; set; }

    /// <summary>
    /// Inverti segno  (S/N) se S , saldo avere diventa positivo e viceversa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vr_invsegno { get; set; } = null!;

    /// <summary>
    /// Perc. detraibilità delle voce
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal vr_percdetr { get; set; }

    /// <summary>
    /// applica sempre la % detraibilità S/N (se N lo confronta con il valore contabile)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vr_appsemp { get; set; } = null!;

    /// <summary>
    /// riga voce di riclass. a cui si riferisce la % di detraibilità (voce ricl. riferimento detraib.)
    /// </summary>
    public int vr_vricrif { get; set; }

    /// <summary>
    /// Tipo valore : 0=saldo contabile deducibile (B),  6=quota ded. del saldo(D)  7 =quota inded. del saldo(E) 8=saldo contab indeduc (C) 9=saldo contabile civilistico (A) (da proporre in anpvric)
    /// </summary>
    public short vr_tipoval { get; set; }

    /// <summary>
    /// Tipo valore da prelevare da archivio cesp. : 0=investimenti, 1=ammortamenti, 2=cessioni, 3=inv. netti, 4=manut.e rip.  (da proporre in anpvric) 5=non interessa
    /// </summary>
    public short vr_tipovalces { get; set; }

    /// <summary>
    /// increm/decr totalizz. 1 (0=no +1 = incrementa -1 = decrementa)
    /// </summary>
    public short vr_incrdectot1 { get; set; }

    /// <summary>
    /// increm/decr totalizz. 2  (0=no +1 = incrementa -1 = decrementa)
    /// </summary>
    public short vr_incrdectot2 { get; set; }

    /// <summary>
    /// increm/decr totalizz. 3  (0=no +1 = incrementa -1 = decrementa)
    /// </summary>
    public short vr_incrdectot3 { get; set; }

    /// <summary>
    /// quale valori increm. nei total. (0=tutti e 3, 1= solo A, 2 = solo B, 3 = solo C, 4 = A e B, 5 = A e C, 6 = B e C)
    /// </summary>
    public short vr_valtotal { get; set; }
}
